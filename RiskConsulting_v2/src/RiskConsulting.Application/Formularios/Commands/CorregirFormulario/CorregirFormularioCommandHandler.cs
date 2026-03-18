using MediatR;
using Microsoft.Extensions.Logging;
using RiskConsulting.Application.Formularios.Dtos;
using RiskConsulting.Domain.Entities.Formularios;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Formularios.Commands.CorregirFormulario;

public sealed class CorregirFormularioCommandHandler
    : IRequestHandler<CorregirFormularioCommand, FormularioSummaryDto>
{
    private readonly IFormularioRepository          _formularioRepository;
    private readonly IHistorialFormularioRepository _historialRepository;
    private readonly ILogger<CorregirFormularioCommandHandler> _logger;

    public CorregirFormularioCommandHandler(
        IFormularioRepository          formularioRepository,
        IHistorialFormularioRepository historialRepository,
        ILogger<CorregirFormularioCommandHandler> logger)
    {
        _formularioRepository = formularioRepository;
        _historialRepository  = historialRepository;
        _logger               = logger;
    }

    public async Task<FormularioSummaryDto> Handle(
        CorregirFormularioCommand request,
        CancellationToken cancellationToken)
    {
        var formulario = await _formularioRepository.GetByIdAsync(request.IdFormulario, cancellationToken)
            ?? throw new FormularioNotFoundException(request.IdFormulario);

        // Solo el dueño del formulario puede corregirlo
        if (formulario.IdUsuarioCreador != request.IdUsuario)
            throw new AccesoNoAutorizadoException("Solo el dueño del formulario puede marcarlo como corregido.");

        var estadoActual = (EstadoFormularioEnum)formulario.IdEstado;

        if (estadoActual != EstadoFormularioEnum.RevisionContraparte)
            throw new EstadoInvalidoException(estadoActual.ToString(), "CorregirFormulario");

        formulario.IdEstado          = (int)EstadoFormularioEnum.Corregido;
        formulario.FechaModificacion = DateTime.UtcNow;

        await _formularioRepository.UpdateAsync(formulario, cancellationToken);

        await _historialRepository.AddAsync(new HistorialEstadoFormulario
        {
            IdFormulario   = formulario.IdFormulario,
            EstadoAnterior = (int)EstadoFormularioEnum.RevisionContraparte,
            EstadoNuevo    = (int)EstadoFormularioEnum.Corregido,
            IdUsuario      = request.IdUsuario,
            FechaCambio    = DateTime.UtcNow
        }, cancellationToken);

        _logger.LogInformation(
            "Formulario {IdFormulario} corregido — RevisionContraparte → Corregido. Usuario: {IdUsuario}",
            formulario.IdFormulario, request.IdUsuario);

        return FormularioSummaryDto.FromEntity(formulario);
    }
}
