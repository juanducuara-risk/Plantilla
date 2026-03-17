using MediatR;
using Microsoft.Extensions.Logging;
using RiskConsulting.Application.Formularios.Dtos;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Formularios.Commands.RechazarFormulario;

public sealed class RechazarFormularioCommandHandler
    : IRequestHandler<RechazarFormularioCommand, FormularioSummaryDto>
{
    private readonly IFormularioRepository _formularioRepository;
    private readonly ILogger<RechazarFormularioCommandHandler> _logger;

    public RechazarFormularioCommandHandler(
        IFormularioRepository formularioRepository,
        ILogger<RechazarFormularioCommandHandler> logger)
    {
        _formularioRepository = formularioRepository;
        _logger = logger;
    }

    public async Task<FormularioSummaryDto> Handle(
        RechazarFormularioCommand request,
        CancellationToken cancellationToken)
    {
        var formulario = await _formularioRepository.GetByIdAsync(request.IdFormulario, cancellationToken)
            ?? throw new FormularioNotFoundException(request.IdFormulario);

        var estadoActual = (EstadoFormularioEnum)formulario.IdEstado;

        if (estadoActual is not (EstadoFormularioEnum.RevisionDM or EstadoFormularioEnum.RevisionCompliance))
            throw new EstadoInvalidoException(estadoActual.ToString(), "RechazarFormulario");

        var estadoAnterior           = estadoActual;
        formulario.IdEstado          = (int)EstadoFormularioEnum.Rechazado;
        formulario.MotivoRechazo     = request.MotivoRechazo;
        formulario.FechaModificacion = DateTime.UtcNow;

        await _formularioRepository.UpdateAsync(formulario, cancellationToken);

        _logger.LogInformation(
            "Formulario {IdFormulario} — transición {EstadoAnterior} → {EstadoNuevo}. Usuario: {IdUsuario}",
            formulario.IdFormulario,
            estadoAnterior,
            EstadoFormularioEnum.Rechazado,
            request.IdUsuario);

        return FormularioSummaryDto.FromEntity(formulario);
    }
}
