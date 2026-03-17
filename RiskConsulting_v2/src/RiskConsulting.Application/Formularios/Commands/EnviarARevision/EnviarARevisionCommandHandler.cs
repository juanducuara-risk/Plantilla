using MediatR;
using Microsoft.Extensions.Logging;
using RiskConsulting.Application.Formularios.Dtos;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Formularios.Commands.EnviarARevision;

public sealed class EnviarARevisionCommandHandler
    : IRequestHandler<EnviarARevisionCommand, FormularioSummaryDto>
{
    private readonly IFormularioRepository _formularioRepository;
    private readonly ILogger<EnviarARevisionCommandHandler> _logger;

    public EnviarARevisionCommandHandler(
        IFormularioRepository formularioRepository,
        ILogger<EnviarARevisionCommandHandler> logger)
    {
        _formularioRepository = formularioRepository;
        _logger = logger;
    }

    public async Task<FormularioSummaryDto> Handle(
        EnviarARevisionCommand request,
        CancellationToken cancellationToken)
    {
        var formulario = await _formularioRepository.GetByIdAsync(request.IdFormulario, cancellationToken)
            ?? throw new FormularioNotFoundException(request.IdFormulario);

        var estadoActual = (EstadoFormularioEnum)formulario.IdEstado;

        if (estadoActual is not (EstadoFormularioEnum.Guardado or EstadoFormularioEnum.Corregido))
            throw new EstadoInvalidoException(estadoActual.ToString(), "EnviarARevision");

        var estadoAnterior = estadoActual;
        formulario.IdEstado          = (int)EstadoFormularioEnum.RevisionDM;
        formulario.FechaModificacion = DateTime.UtcNow;

        await _formularioRepository.UpdateAsync(formulario, cancellationToken);

        _logger.LogInformation(
            "Formulario {IdFormulario} — transición {EstadoAnterior} → {EstadoNuevo}. Usuario: {IdUsuario}",
            formulario.IdFormulario,
            estadoAnterior,
            EstadoFormularioEnum.RevisionDM,
            request.IdUsuario);

        return FormularioSummaryDto.FromEntity(formulario);
    }
}
