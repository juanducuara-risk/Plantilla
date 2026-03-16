using MediatR;
using Microsoft.Extensions.Logging;
using RiskConsulting.Application.Auth.Dtos;
using RiskConsulting.Application.Common.Interfaces;
using RefreshTokenEntity = RiskConsulting.Domain.Entities.Usuarios.RefreshToken;
using RiskConsulting.Domain.Entities.Usuarios;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ILogger<LoginCommandHandler> _logger;

    private const int AccessTokenExpirationMinutes = 15;

    public LoginCommandHandler(
        IUsuarioRepository usuarioRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        ILogger<LoginCommandHandler> logger)
    {
        _usuarioRepository = usuarioRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _logger = logger;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // 1-4. Buscar usuario interno primero, luego externo
        var (idUsuario, nombreCompleto, email, rol, esExterno) =
            await ResolverUsuarioAsync(request.UsuarioOIdentificacion, request.Password, cancellationToken);

        // 7. Generar tokens
        var accessToken = _jwtTokenService.GenerarAccessToken(idUsuario, nombreCompleto, email, rol);
        var refreshTokenString = _jwtTokenService.GenerarRefreshToken();
        var accessTokenExpira = DateTime.UtcNow.AddMinutes(AccessTokenExpirationMinutes);

        // 8. Persistir RefreshToken
        var refreshToken = new RefreshTokenEntity
        {
            Token = refreshTokenString,
            IdUsuario = esExterno ? null : idUsuario,
            IdUsuarioExterno = esExterno ? idUsuario : null,
            Expira = DateTime.UtcNow.AddDays(7),
            Revocado = false,
            FechaCreacion = DateTime.UtcNow
        };

        await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);

        // 9-10. Actualizar UltimoAcceso y loguear
        if (!esExterno)
        {
            var usuario = await _usuarioRepository.GetByUsuarioNameAsync(request.UsuarioOIdentificacion, cancellationToken);
            if (usuario is not null)
            {
                usuario.UltimoAcceso = DateTime.UtcNow;
                await _usuarioRepository.UpdateAsync(usuario, cancellationToken);
            }
        }

        _logger.LogInformation(
            "Login exitoso. IdUsuario: {IdUsuario}, Tipo: {Tipo}",
            idUsuario,
            esExterno ? "Externo" : "Interno");

        // 11. Retornar respuesta
        return new AuthResponseDto(
            AccessToken: accessToken,
            RefreshToken: refreshTokenString,
            AccessTokenExpira: accessTokenExpira,
            Perfil: new UsuarioPerfilDto(
                IdUsuario: idUsuario,
                NombreCompleto: nombreCompleto,
                Email: email,
                Rol: rol.ToString(),
                EsUsuarioInterno: !esExterno));
    }

    private async Task<(int IdUsuario, string NombreCompleto, string Email, RolEnum Rol, bool EsExterno)>
        ResolverUsuarioAsync(string usuarioOIdentificacion, string password, CancellationToken ct)
    {
        // Intento 1: usuario interno
        var interno = await _usuarioRepository.GetByUsuarioNameAsync(usuarioOIdentificacion, ct);
        if (interno is not null)
        {
            if (!_passwordHasher.Verificar(password, interno.PasswordHash))
                throw new AccesoNoAutorizadoException("Credenciales inválidas.");

            if (!interno.Activo)
                throw new AccesoNoAutorizadoException("El usuario está inactivo.");

            var rol = (RolEnum)interno.IdRol;
            return (interno.IdUsuario, interno.NombreCompleto, interno.Email, rol, false);
        }

        // Intento 2: usuario externo
        var externo = await _usuarioRepository.GetByIdentificacionAsync(usuarioOIdentificacion, ct);
        if (externo is not null)
        {
            if (!_passwordHasher.Verificar(password, externo.PasswordHash))
                throw new AccesoNoAutorizadoException("Credenciales inválidas.");

            if (!externo.Activo)
                throw new AccesoNoAutorizadoException("El usuario está inactivo.");

            var nombreCompleto = $"{externo.Nombres} {externo.Apellidos}".Trim();
            return (externo.IdRegister, nombreCompleto, externo.Email, RolEnum.UsuarioExterno, true);
        }

        throw new AccesoNoAutorizadoException("Credenciales inválidas.");
    }
}
