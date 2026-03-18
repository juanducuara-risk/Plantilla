using MediatR;
using Microsoft.Extensions.Logging;
using RiskConsulting.Application.Common.Interfaces;
using RiskConsulting.Application.Registro.Dtos;
using RiskConsulting.Domain.Entities.Formularios;
using RiskConsulting.Domain.Entities.Usuarios;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Registro.Commands.RegistrarContraparte;

public sealed class RegistrarContraparteCommandHandler
    : IRequestHandler<RegistrarContraparteCommand, RegistroResultDto>
{
    private readonly IUsuarioRepository   _usuarioRepository;
    private readonly IFormularioRepository _formularioRepository;
    private readonly IPasswordHasher      _passwordHasher;
    private readonly IUnitOfWork          _unitOfWork;
    private readonly IEmailService        _emailService;
    private readonly ILogger<RegistrarContraparteCommandHandler> _logger;

    public RegistrarContraparteCommandHandler(
        IUsuarioRepository   usuarioRepository,
        IFormularioRepository formularioRepository,
        IPasswordHasher      passwordHasher,
        IUnitOfWork          unitOfWork,
        IEmailService        emailService,
        ILogger<RegistrarContraparteCommandHandler> logger)
    {
        _usuarioRepository    = usuarioRepository;
        _formularioRepository = formularioRepository;
        _passwordHasher       = passwordHasher;
        _unitOfWork           = unitOfWork;
        _emailService         = emailService;
        _logger               = logger;
    }

    public async Task<RegistroResultDto> Handle(
        RegistrarContraparteCommand request,
        CancellationToken cancellationToken)
    {
        // Validar duplicados antes de iniciar transacción
        var existente = await _usuarioRepository
            .GetByIdentificacionAsync(request.Identificacion, cancellationToken);

        if (existente is not null)
            throw new InvalidOperationException(
                $"Ya existe un usuario externo con la identificación '{request.Identificacion}'.");

        var emailEnUso = await _usuarioRepository
            .ExisteEmailExternoAsync(request.Email, cancellationToken);

        if (emailEnUso)
            throw new InvalidOperationException(
                $"El correo '{request.Email}' ya está registrado.");

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var usuarioExterno = new UsuarioExterno
            {
                Nombres        = request.Nombres,
                Apellidos      = request.Apellidos,
                Identificacion = request.Identificacion,
                Email          = request.Email,
                PasswordHash   = _passwordHasher.Hashear(request.Password),
                Activo         = true,
                FechaRegistro  = DateTime.UtcNow
            };

            await _usuarioRepository.AddUsuarioExternoAsync(usuarioExterno, cancellationToken);

            var formulario = new FormularioDatosBasicos
            {
                IdTipoFormulario  = request.IdTipoFormulario,
                IdTipoPersona     = request.IdTipoPersona,
                IdEstado          = (int)EstadoFormularioEnum.Guardado,
                Documento         = request.Identificacion,
                IdTipoDocumento   = request.IdTipoDocumento,
                IdUsuarioCreador  = usuarioExterno.IdRegister,
                FechaCreacion     = DateTime.UtcNow,
                FechaModificacion = DateTime.UtcNow
            };

            await _formularioRepository.AddAsync(formulario, cancellationToken);

            await _unitOfWork.CommitAsync(cancellationToken);

            _logger.LogInformation(
                "Auto-registro completado. UsuarioExterno: {IdRegister}, Formulario: {IdFormulario}, Identificacion: {Identificacion}",
                usuarioExterno.IdRegister,
                formulario.IdFormulario,
                request.Identificacion);

            await _emailService.SendAsync(
                usuarioExterno.Email,
                "Bienvenido a RiskConsulting KYC",
                $"<p>Estimado/a <strong>{request.Nombres} {request.Apellidos}</strong>,</p>" +
                "<p>Su registro en el portal KYC ha sido completado exitosamente.</p>" +
                $"<p>Su formulario (N.° {formulario.IdFormulario}) ha sido creado y puede comenzar a completarlo ingresando al sistema.</p>" +
                "<p>Gracias por confiar en nosotros.</p>",
                cancellationToken);

            return new RegistroResultDto(
                IdUsuarioExterno: usuarioExterno.IdRegister,
                IdFormulario:     formulario.IdFormulario,
                MensajeBienvenida: $"Bienvenido, {request.Nombres}. Su registro ha sido completado exitosamente.");
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
