using MediatR;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Usuarios.Commands.ToggleEstado;

public sealed class ToggleEstadoCommandHandler : IRequestHandler<ToggleEstadoCommand>
{
    private readonly IUsuarioRepository _usuarioRepository;

    public ToggleEstadoCommandHandler(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task Handle(ToggleEstadoCommand request, CancellationToken cancellationToken)
    {
        var usuario = await _usuarioRepository.GetByIdAsync(request.IdUsuario, cancellationToken)
            ?? throw new UsuarioNotFoundException($"No se encontró el usuario con Id {request.IdUsuario}.");

        usuario.Activo = !usuario.Activo;

        await _usuarioRepository.UpdateAsync(usuario, cancellationToken);
    }
}
