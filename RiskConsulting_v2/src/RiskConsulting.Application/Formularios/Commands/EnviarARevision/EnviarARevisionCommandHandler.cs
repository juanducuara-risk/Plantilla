using MediatR;
using Microsoft.Extensions.Logging;
using RiskConsulting.Application.Common.Interfaces;
using RiskConsulting.Application.Formularios.Dtos;
using RiskConsulting.Domain.Entities.Formularios;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Formularios.Commands.EnviarARevision;

public sealed class EnviarARevisionCommandHandler
    : IRequestHandler<EnviarARevisionCommand, FormularioSummaryDto>
{
    private readonly IFormularioRepository             _formularioRepository;
    private readonly IHistorialFormularioRepository    _historialRepository;
    private readonly IUsuarioRepository                _usuarioRepository;
    private readonly IEmailService                     _emailService;
    private readonly ILogger<EnviarARevisionCommandHandler> _logger;

    public EnviarARevisionCommandHandler(
        IFormularioRepository             formularioRepository,
        IHistorialFormularioRepository    historialRepository,
        IUsuarioRepository                usuarioRepository,
        IEmailService                     emailService,
        ILogger<EnviarARevisionCommandHandler> logger)
    {
        _formularioRepository = formularioRepository;
        _historialRepository  = historialRepository;
        _usuarioRepository    = usuarioRepository;
        _emailService         = emailService;
        _logger               = logger;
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

        var estadoAnterior           = estadoActual;
        formulario.IdEstado          = (int)EstadoFormularioEnum.RevisionDM;
        formulario.FechaModificacion = DateTime.UtcNow;

        await _formularioRepository.UpdateAsync(formulario, cancellationToken);

        await _historialRepository.AddAsync(new HistorialEstadoFormulario
        {
            IdFormulario   = formulario.IdFormulario,
            EstadoAnterior = (int)estadoAnterior,
            EstadoNuevo    = (int)EstadoFormularioEnum.RevisionDM,
            IdUsuario      = request.IdUsuario,
            FechaCambio    = DateTime.UtcNow
        }, cancellationToken);

        _logger.LogInformation(
            "Formulario {IdFormulario} — transición {EstadoAnterior} → {EstadoNuevo}. Usuario: {IdUsuario}",
            formulario.IdFormulario,
            estadoAnterior,
            EstadoFormularioEnum.RevisionDM,
            request.IdUsuario);

        var contraparte = await _usuarioRepository
            .GetExternoByIdAsync(formulario.IdUsuarioCreador, cancellationToken);

        if (contraparte is not null)
        {
            await _emailService.SendAsync(
                contraparte.Email,
                "Su formulario fue recibido y está en revisión",
                $"<p>Estimado/a <strong>{contraparte.Nombres} {contraparte.Apellidos}</strong>,</p>" +
                $"<p>Su formulario KYC (N.° {formulario.IdFormulario}) ha sido recibido y se encuentra en proceso de revisión.</p>" +
                "<p>Le notificaremos cuando haya una actualización.</p>",
                cancellationToken);
        }

        return FormularioSummaryDto.FromEntity(formulario);
    }
}
