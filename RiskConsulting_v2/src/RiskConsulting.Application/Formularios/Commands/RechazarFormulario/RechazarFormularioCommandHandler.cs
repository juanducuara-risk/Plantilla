using MediatR;
using Microsoft.Extensions.Logging;
using RiskConsulting.Application.Common.Interfaces;
using RiskConsulting.Application.Formularios.Dtos;
using RiskConsulting.Domain.Entities.Formularios;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Formularios.Commands.RechazarFormulario;

public sealed class RechazarFormularioCommandHandler
    : IRequestHandler<RechazarFormularioCommand, FormularioSummaryDto>
{
    private readonly IFormularioRepository          _formularioRepository;
    private readonly IHistorialFormularioRepository _historialRepository;
    private readonly IUsuarioRepository             _usuarioRepository;
    private readonly IEmailService                  _emailService;
    private readonly ILogger<RechazarFormularioCommandHandler> _logger;

    public RechazarFormularioCommandHandler(
        IFormularioRepository          formularioRepository,
        IHistorialFormularioRepository historialRepository,
        IUsuarioRepository             usuarioRepository,
        IEmailService                  emailService,
        ILogger<RechazarFormularioCommandHandler> logger)
    {
        _formularioRepository = formularioRepository;
        _historialRepository  = historialRepository;
        _usuarioRepository    = usuarioRepository;
        _emailService         = emailService;
        _logger               = logger;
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

        await _historialRepository.AddAsync(new HistorialEstadoFormulario
        {
            IdFormulario   = formulario.IdFormulario,
            EstadoAnterior = (int)estadoAnterior,
            EstadoNuevo    = (int)EstadoFormularioEnum.Rechazado,
            IdUsuario      = request.IdUsuario,
            Observacion    = request.MotivoRechazo,
            FechaCambio    = DateTime.UtcNow
        }, cancellationToken);

        _logger.LogInformation(
            "Formulario {IdFormulario} — transición {EstadoAnterior} → {EstadoNuevo}. Usuario: {IdUsuario}",
            formulario.IdFormulario,
            estadoAnterior,
            EstadoFormularioEnum.Rechazado,
            request.IdUsuario);

        var contraparte = await _usuarioRepository
            .GetExternoByIdAsync(formulario.IdUsuarioCreador, cancellationToken);

        if (contraparte is not null)
        {
            await _emailService.SendAsync(
                contraparte.Email,
                "Su formulario KYC no ha sido aprobado",
                $"<p>Estimado/a <strong>{contraparte.Nombres} {contraparte.Apellidos}</strong>,</p>" +
                $"<p>Lamentamos informarle que su formulario KYC (N.° {formulario.IdFormulario}) no ha podido ser aprobado por la siguiente razón:</p>" +
                $"<blockquote>{request.MotivoRechazo}</blockquote>" +
                "<p>Si considera que existe un error, comuníquese con nuestro equipo de soporte.</p>",
                cancellationToken);
        }

        return FormularioSummaryDto.FromEntity(formulario);
    }
}
