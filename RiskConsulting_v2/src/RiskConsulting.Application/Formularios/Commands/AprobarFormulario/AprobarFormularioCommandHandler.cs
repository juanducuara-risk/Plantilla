using MediatR;
using Microsoft.Extensions.Logging;
using RiskConsulting.Application.Formularios.Dtos;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Formularios.Commands.AprobarFormulario;

public sealed class AprobarFormularioCommandHandler
    : IRequestHandler<AprobarFormularioCommand, FormularioSummaryDto>
{
    private readonly IFormularioRepository _formularioRepository;
    private readonly ILogger<AprobarFormularioCommandHandler> _logger;

    public AprobarFormularioCommandHandler(
        IFormularioRepository formularioRepository,
        ILogger<AprobarFormularioCommandHandler> logger)
    {
        _formularioRepository = formularioRepository;
        _logger = logger;
    }

    public async Task<FormularioSummaryDto> Handle(
        AprobarFormularioCommand request,
        CancellationToken cancellationToken)
    {
        var formulario = await _formularioRepository.GetByIdAsync(request.IdFormulario, cancellationToken)
            ?? throw new FormularioNotFoundException(request.IdFormulario);

        var estadoActual = (EstadoFormularioEnum)formulario.IdEstado;
        var rol          = (RolEnum)request.IdRol;

        EstadoFormularioEnum estadoNuevo = rol switch
        {
            RolEnum.VerificadorDM when estadoActual == EstadoFormularioEnum.RevisionDM
                => EstadoFormularioEnum.RevisionCompliance,

            RolEnum.VerificadorCompliance when estadoActual == EstadoFormularioEnum.RevisionCompliance
                => EstadoFormularioEnum.Aprobado,

            RolEnum.VerificadorDM
                => throw new EstadoInvalidoException(estadoActual.ToString(), $"Aprobar como {rol}"),

            RolEnum.VerificadorCompliance
                => throw new EstadoInvalidoException(estadoActual.ToString(), $"Aprobar como {rol}"),

            _ => throw new EstadoInvalidoException(estadoActual.ToString(), $"Aprobar como {rol}")
        };

        var estadoAnterior           = estadoActual;
        formulario.IdEstado          = (int)estadoNuevo;
        formulario.FechaModificacion = DateTime.UtcNow;

        await _formularioRepository.UpdateAsync(formulario, cancellationToken);

        _logger.LogInformation(
            "Formulario {IdFormulario} — transición {EstadoAnterior} → {EstadoNuevo}. Usuario: {IdUsuario}",
            formulario.IdFormulario,
            estadoAnterior,
            estadoNuevo,
            request.IdUsuario);

        return FormularioSummaryDto.FromEntity(formulario);
    }
}
