using MediatR;
using Microsoft.Extensions.Logging;
using RiskConsulting.Application.Formularios.Dtos;
using RiskConsulting.Domain.Entities.Formularios;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Formularios.Commands.AutoGuardarFormulario;

public sealed class AutoGuardarFormularioCommandHandler
    : IRequestHandler<AutoGuardarFormularioCommand, FormularioSummaryDto>
{
    private readonly IFormularioRepository _formularioRepository;
    private readonly ILogger<AutoGuardarFormularioCommandHandler> _logger;

    public AutoGuardarFormularioCommandHandler(
        IFormularioRepository formularioRepository,
        ILogger<AutoGuardarFormularioCommandHandler> logger)
    {
        _formularioRepository = formularioRepository;
        _logger               = logger;
    }

    public async Task<FormularioSummaryDto> Handle(
        AutoGuardarFormularioCommand request,
        CancellationToken cancellationToken)
    {
        var formulario = await _formularioRepository.GetByIdAsync(request.IdFormulario, cancellationToken)
            ?? throw new FormularioNotFoundException(request.IdFormulario);

        var estadoActual = (EstadoFormularioEnum)formulario.IdEstado;

        // Solo se puede editar en estos tres estados
        if (estadoActual is not (EstadoFormularioEnum.Guardado
                              or EstadoFormularioEnum.RevisionContraparte
                              or EstadoFormularioEnum.Corregido))
            throw new EstadoInvalidoException(estadoActual.ToString(), "AutoGuardar");

        // Actualizar PersonaNatural si aplica
        if (formulario.IdTipoPersona == (int)TipoPersonaEnum.Natural && formulario.PersonaNatural is not null)
        {
            var pn = formulario.PersonaNatural;
            if (request.PrimerNombre     is not null) pn.PrimerNombre     = request.PrimerNombre;
            if (request.SegundoNombre    is not null) pn.SegundoNombre    = request.SegundoNombre;
            if (request.PrimerApellido   is not null) pn.PrimerApellido   = request.PrimerApellido;
            if (request.SegundoApellido  is not null) pn.SegundoApellido  = request.SegundoApellido;
            if (request.FechaNacimiento  is not null) pn.FechaNacimiento  = request.FechaNacimiento.Value;
            if (request.LugarNacimiento  is not null) pn.LugarNacimiento  = request.LugarNacimiento;
            if (request.IdPaisNacionalidad is not null) pn.IdPaisNacionalidad = request.IdPaisNacionalidad;
            if (request.IdEstadoCivil    is not null) pn.IdEstadoCivil    = request.IdEstadoCivil;
            if (request.IdProfesion      is not null) pn.IdProfesion      = request.IdProfesion;
            if (request.Cargo            is not null) pn.Cargo            = request.Cargo;
            if (request.EmailPersona     is not null) pn.Email            = request.EmailPersona;
            if (request.Telefono         is not null) pn.Telefono         = request.Telefono;
        }

        // Actualizar PersonaJuridica si aplica
        if (formulario.IdTipoPersona == (int)TipoPersonaEnum.Juridica && formulario.PersonaJuridica is not null)
        {
            var pj = formulario.PersonaJuridica;
            if (request.RazonSocial        is not null) pj.RazonSocial        = request.RazonSocial;
            if (request.NombreComercial    is not null) pj.NombreComercial    = request.NombreComercial;
            if (request.FechaConstitucion  is not null) pj.FechaConstitucion  = request.FechaConstitucion;
            if (request.IdPaisConstitucion is not null) pj.IdPaisConstitucion = request.IdPaisConstitucion;
            if (request.IdCiiu             is not null) pj.IdCiiu             = request.IdCiiu;
            if (request.TipoSociedad       is not null) pj.TipoSociedad       = request.TipoSociedad;
            if (request.EmailJuridica      is not null) pj.Email              = request.EmailJuridica;
            if (request.TelefonoJuridico   is not null) pj.Telefono           = request.TelefonoJuridico;
            if (request.DireccionPrincipal is not null) pj.DireccionPrincipal = request.DireccionPrincipal;
        }

        formulario.FechaModificacion = DateTime.UtcNow;
        await _formularioRepository.UpdateAsync(formulario, cancellationToken);

        _logger.LogInformation(
            "AutoGuardado formulario {IdFormulario}. Usuario: {IdUsuario}",
            formulario.IdFormulario, request.IdUsuario);

        return FormularioSummaryDto.FromEntity(formulario);
    }
}
