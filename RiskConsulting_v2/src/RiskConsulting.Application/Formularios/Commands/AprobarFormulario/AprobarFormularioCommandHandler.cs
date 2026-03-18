using MediatR;
using Microsoft.Extensions.Logging;
using RiskConsulting.Application.Common.Interfaces;
using RiskConsulting.Application.Formularios.Dtos;
using RiskConsulting.Domain.Entities.Formularios;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Formularios.Commands.AprobarFormulario;

public sealed class AprobarFormularioCommandHandler
    : IRequestHandler<AprobarFormularioCommand, FormularioSummaryDto>
{
    private readonly IFormularioRepository          _formularioRepository;
    private readonly IHistorialFormularioRepository _historialRepository;
    private readonly IUsuarioRepository             _usuarioRepository;
    private readonly IEmailService                  _emailService;
    private readonly ILogger<AprobarFormularioCommandHandler> _logger;

    public AprobarFormularioCommandHandler(
        IFormularioRepository          formularioRepository,
        IHistorialFormularioRepository historialRepository,
        IUsuarioRepository             usuarioRepository,
        IEmailService                  emailService,
        ILogger<AprobarFormularioCommandHandler> logger)
    {
        _formularioRepository = formularioRepository;
        _historialRepository  = historialRepository;
        _usuarioRepository    = usuarioRepository;
        _emailService         = emailService;
        _logger               = logger;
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

        await _historialRepository.AddAsync(new HistorialEstadoFormulario
        {
            IdFormulario   = formulario.IdFormulario,
            EstadoAnterior = (int)estadoAnterior,
            EstadoNuevo    = (int)estadoNuevo,
            IdUsuario      = request.IdUsuario,
            FechaCambio    = DateTime.UtcNow
        }, cancellationToken);

        _logger.LogInformation(
            "Formulario {IdFormulario} — transición {EstadoAnterior} → {EstadoNuevo}. Usuario: {IdUsuario}",
            formulario.IdFormulario,
            estadoAnterior,
            estadoNuevo,
            request.IdUsuario);

        var contraparte = await _usuarioRepository
            .GetExternoByIdAsync(formulario.IdUsuarioCreador, cancellationToken);

        if (contraparte is not null)
        {
            var (asunto, cuerpo) = estadoNuevo switch
            {
                EstadoFormularioEnum.RevisionCompliance =>
                    ("Su formulario está en revisión de Compliance",
                     $"<p>Estimado/a <strong>{contraparte.Nombres} {contraparte.Apellidos}</strong>,</p>" +
                     $"<p>Su formulario KYC (N.° {formulario.IdFormulario}) ha superado la primera revisión y ahora está siendo evaluado por el equipo de Compliance.</p>" +
                     "<p>Le notificaremos cuando haya una actualización.</p>"),

                EstadoFormularioEnum.Aprobado =>
                    ("¡Su formulario KYC ha sido aprobado!",
                     $"<p>Estimado/a <strong>{contraparte.Nombres} {contraparte.Apellidos}</strong>,</p>" +
                     $"<p>Nos complace informarle que su formulario KYC (N.° {formulario.IdFormulario}) ha sido <strong>aprobado</strong> exitosamente.</p>" +
                     "<p>Gracias por su colaboración.</p>"),

                _ => (string.Empty, string.Empty)
            };

            if (!string.IsNullOrEmpty(asunto))
                await _emailService.SendAsync(contraparte.Email, asunto, cuerpo, cancellationToken);
        }

        return FormularioSummaryDto.FromEntity(formulario);
    }
}
