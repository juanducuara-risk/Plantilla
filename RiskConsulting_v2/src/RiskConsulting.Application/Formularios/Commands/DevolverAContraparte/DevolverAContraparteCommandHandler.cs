using MediatR;
using Microsoft.Extensions.Logging;
using RiskConsulting.Application.Common.Interfaces;
using RiskConsulting.Application.Formularios.Dtos;
using RiskConsulting.Domain.Entities.Formularios;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Formularios.Commands.DevolverAContraparte;

public sealed class DevolverAContraparteCommandHandler
    : IRequestHandler<DevolverAContraparteCommand, FormularioSummaryDto>
{
    private readonly IFormularioRepository          _formularioRepository;
    private readonly IHistorialFormularioRepository _historialRepository;
    private readonly IUsuarioRepository             _usuarioRepository;
    private readonly IEmailService                  _emailService;
    private readonly ILogger<DevolverAContraparteCommandHandler> _logger;

    public DevolverAContraparteCommandHandler(
        IFormularioRepository          formularioRepository,
        IHistorialFormularioRepository historialRepository,
        IUsuarioRepository             usuarioRepository,
        IEmailService                  emailService,
        ILogger<DevolverAContraparteCommandHandler> logger)
    {
        _formularioRepository = formularioRepository;
        _historialRepository  = historialRepository;
        _usuarioRepository    = usuarioRepository;
        _emailService         = emailService;
        _logger               = logger;
    }

    public async Task<FormularioSummaryDto> Handle(
        DevolverAContraparteCommand request,
        CancellationToken cancellationToken)
    {
        var formulario = await _formularioRepository.GetByIdAsync(request.IdFormulario, cancellationToken)
            ?? throw new FormularioNotFoundException(request.IdFormulario);

        var estadoActual = (EstadoFormularioEnum)formulario.IdEstado;
        var rol          = (RolEnum)request.IdRol;

        // Solo VerificadorDM o VerificadorCompliance pueden devolver a la contraparte
        if (rol is not (RolEnum.VerificadorDM or RolEnum.VerificadorCompliance))
            throw new AccesoNoAutorizadoException("Solo los verificadores pueden devolver formularios a la contraparte.");

        // Solo se puede devolver si está en RevisionDM o RevisionCompliance
        if (estadoActual is not (EstadoFormularioEnum.RevisionDM or EstadoFormularioEnum.RevisionCompliance))
            throw new EstadoInvalidoException(estadoActual.ToString(), "DevolverAContraparte");

        var estadoAnterior           = estadoActual;
        formulario.IdEstado          = (int)EstadoFormularioEnum.RevisionContraparte;
        formulario.MotivoRechazo     = request.ObservacionDevolucion; // campo reaprovechado para observaciones
        formulario.FechaModificacion = DateTime.UtcNow;

        await _formularioRepository.UpdateAsync(formulario, cancellationToken);

        await _historialRepository.AddAsync(new HistorialEstadoFormulario
        {
            IdFormulario   = formulario.IdFormulario,
            EstadoAnterior = (int)estadoAnterior,
            EstadoNuevo    = (int)EstadoFormularioEnum.RevisionContraparte,
            IdUsuario      = request.IdUsuario,
            Observacion    = request.ObservacionDevolucion,
            FechaCambio    = DateTime.UtcNow
        }, cancellationToken);

        _logger.LogInformation(
            "Formulario {IdFormulario} devuelto a contraparte — {EstadoAnterior} → RevisionContraparte. Usuario: {IdUsuario}",
            formulario.IdFormulario, estadoAnterior, request.IdUsuario);

        var contraparte = await _usuarioRepository
            .GetExternoByIdAsync(formulario.IdUsuarioCreador, cancellationToken);

        if (contraparte is not null)
        {
            await _emailService.SendAsync(
                contraparte.Email,
                "Su formulario requiere correcciones",
                $"<p>Estimado/a <strong>{contraparte.Nombres} {contraparte.Apellidos}</strong>,</p>" +
                $"<p>Su formulario KYC (N.° {formulario.IdFormulario}) ha sido devuelto para que realice las siguientes correcciones:</p>" +
                $"<blockquote>{request.ObservacionDevolucion}</blockquote>" +
                "<p>Por favor, ingrese al sistema, realice los ajustes indicados y vuelva a enviar el formulario.</p>",
                cancellationToken);
        }

        return FormularioSummaryDto.FromEntity(formulario);
    }
}
