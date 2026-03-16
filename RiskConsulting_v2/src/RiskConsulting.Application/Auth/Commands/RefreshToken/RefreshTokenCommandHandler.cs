using System.Security.Claims;
using MediatR;
using RiskConsulting.Application.Auth.Dtos;
using RiskConsulting.Application.Common.Interfaces;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;
using RefreshTokenEntity = RiskConsulting.Domain.Entities.Usuarios.RefreshToken;

namespace RiskConsulting.Application.Auth.Commands.RefreshToken;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponseDto>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IJwtTokenService _jwtTokenService;

    private const int AccessTokenExpirationMinutes = 15;

    public RefreshTokenCommandHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IJwtTokenService jwtTokenService)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        // 1-2. Extraer y validar claims del access token expirado
        var claims = _jwtTokenService.ObtenerClaimsDelToken(request.AccessTokenExpirado);
        if (claims is null)
            throw new AccesoNoAutorizadoException("Token inválido.");

        var idUsuario = int.Parse(
            claims.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? throw new AccesoNoAutorizadoException("Token inválido."));

        var nombreCompleto = claims.FindFirst(ClaimTypes.Name)?.Value
            ?? throw new AccesoNoAutorizadoException("Token inválido.");

        var email = claims.FindFirst(ClaimTypes.Email)?.Value
            ?? throw new AccesoNoAutorizadoException("Token inválido.");

        var rolString = claims.FindFirst(ClaimTypes.Role)?.Value
            ?? throw new AccesoNoAutorizadoException("Token inválido.");

        if (!Enum.TryParse<RolEnum>(rolString, out var rol))
            throw new AccesoNoAutorizadoException("Token inválido.");

        // 3-4. Validar refresh token (el repositorio ya filtra revocado y expirado)
        var refreshTokenActual = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken, cancellationToken);
        if (refreshTokenActual is null)
            throw new AccesoNoAutorizadoException("Refresh token inválido o expirado.");

        // 5. Revocar el refresh token actual (rotación)
        await _refreshTokenRepository.RevokeAsync(request.RefreshToken, cancellationToken);

        // 6. Generar nuevos tokens
        var nuevoAccessToken = _jwtTokenService.GenerarAccessToken(idUsuario, nombreCompleto, email, rol);
        var nuevoRefreshTokenString = _jwtTokenService.GenerarRefreshToken();
        var accessTokenExpira = DateTime.UtcNow.AddMinutes(AccessTokenExpirationMinutes);

        // 7. Persistir nuevo RefreshToken
        var esExterno = rol == RolEnum.UsuarioExterno;
        var nuevoRefreshToken = new RefreshTokenEntity
        {
            Token = nuevoRefreshTokenString,
            IdUsuario = esExterno ? null : idUsuario,
            IdUsuarioExterno = esExterno ? idUsuario : null,
            Expira = DateTime.UtcNow.AddDays(7),
            Revocado = false,
            FechaCreacion = DateTime.UtcNow
        };

        await _refreshTokenRepository.AddAsync(nuevoRefreshToken, cancellationToken);

        // 8. Retornar nueva respuesta
        return new AuthResponseDto(
            AccessToken: nuevoAccessToken,
            RefreshToken: nuevoRefreshTokenString,
            AccessTokenExpira: accessTokenExpira,
            Perfil: new UsuarioPerfilDto(
                IdUsuario: idUsuario,
                NombreCompleto: nombreCompleto,
                Email: email,
                Rol: rolString,
                EsUsuarioInterno: !esExterno));
    }
}
