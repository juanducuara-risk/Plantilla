using MediatR;
using Microsoft.Extensions.Logging;
using RiskConsulting.Application.Formularios.Dtos;
using RiskConsulting.Domain.Entities.Formularios;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Formularios.Commands.CrearFormulario;

public sealed class CrearFormularioCommandHandler
    : IRequestHandler<CrearFormularioCommand, FormularioSummaryDto>
{
    private readonly IFormularioRepository _formularioRepository;
    private readonly ILogger<CrearFormularioCommandHandler> _logger;

    public CrearFormularioCommandHandler(
        IFormularioRepository formularioRepository,
        ILogger<CrearFormularioCommandHandler> logger)
    {
        _formularioRepository = formularioRepository;
        _logger = logger;
    }

    public async Task<FormularioSummaryDto> Handle(
        CrearFormularioCommand request,
        CancellationToken cancellationToken)
    {
        var existe = await _formularioRepository.ExisteDocumentoActivoAsync(
            request.Documento, request.IdTipoFormulario, cancellationToken);

        if (existe)
            throw new DocumentoDuplicadoException(
                $"Ya existe un formulario activo para el documento '{request.Documento}' " +
                $"en el tipo '{(TipoFormularioEnum)request.IdTipoFormulario}'.");

        var formulario = new FormularioDatosBasicos
        {
            IdTipoFormulario  = request.IdTipoFormulario,
            IdTipoPersona     = request.IdTipoPersona,
            Documento         = request.Documento,
            IdTipoDocumento   = request.IdTipoDocumento,
            IdUsuarioCreador  = request.IdUsuarioCreador,
            IdEstado          = (int)EstadoFormularioEnum.Guardado,
            FechaCreacion     = DateTime.UtcNow,
            FechaModificacion = DateTime.UtcNow
        };

        var creado = await _formularioRepository.AddAsync(formulario, cancellationToken);

        _logger.LogInformation(
            "Formulario {IdFormulario} creado. Tipo: {TipoFormulario}, Persona: {TipoPersona}, Documento: {Documento}, Usuario: {IdUsuario}",
            creado.IdFormulario,
            (TipoFormularioEnum)creado.IdTipoFormulario,
            (TipoPersonaEnum)creado.IdTipoPersona,
            creado.Documento,
            creado.IdUsuarioCreador);

        return FormularioSummaryDto.FromEntity(creado);
    }
}
