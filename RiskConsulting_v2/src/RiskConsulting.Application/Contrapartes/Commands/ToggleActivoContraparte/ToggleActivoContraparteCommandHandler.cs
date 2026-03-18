using MediatR;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Contrapartes.Commands.ToggleActivoContraparte;

public sealed class ToggleActivoContraparteCommandHandler : IRequestHandler<ToggleActivoContraparteCommand>
{
    private readonly IUsuarioRepository _usuarioRepository;

    public ToggleActivoContraparteCommandHandler(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task Handle(ToggleActivoContraparteCommand request, CancellationToken cancellationToken)
    {
        var contraparte = await _usuarioRepository
            .GetExternoByIdAsync(request.IdRegister, cancellationToken)
            ?? throw new NotFoundException("CONTRAPARTE_NOT_FOUND",
                $"No se encontró la contraparte con Id {request.IdRegister}.");

        contraparte.Activo = !contraparte.Activo;

        await _usuarioRepository.UpdateUsuarioExternoAsync(contraparte, cancellationToken);
    }
}
