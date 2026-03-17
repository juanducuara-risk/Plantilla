using MediatR;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Usuarios.Commands.CambiarContrasenia;

public sealed class CambiarContraseniaCommandHandler : IRequestHandler<CambiarContraseniaCommand>
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;

    public CambiarContraseniaCommandHandler(
        IUsuarioRepository usuarioRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher)
    {
        _usuarioRepository = usuarioRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task Handle(CambiarContraseniaCommand request, CancellationToken cancellationToken)
    {
        var usuario = await _usuarioRepository.GetByIdAsync(request.IdUsuario, cancellationToken)
            ?? throw new UsuarioNotFoundException($"No se encontró el usuario con Id {request.IdUsuario}.");

        if (!_passwordHasher.Verificar(request.ContraseniaActual, usuario.PasswordHash))
            throw new AccesoNoAutorizadoException("La contraseña actual es incorrecta.");

        usuario.PasswordHash = _passwordHasher.Hashear(request.ContraseniaNueva);

        await _usuarioRepository.UpdateAsync(usuario, cancellationToken);
        await _refreshTokenRepository.RevokeAllByUsuarioAsync(request.IdUsuario, cancellationToken);
    }
}
