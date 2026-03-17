using MediatR;
using RiskConsulting.Application.Usuarios.Dtos;
using RiskConsulting.Domain.Entities.Usuarios;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Usuarios.Commands.CrearUsuario;

public sealed class CrearUsuarioCommandHandler
    : IRequestHandler<CrearUsuarioCommand, UsuarioSummaryDto>
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher _passwordHasher;

    public CrearUsuarioCommandHandler(
        IUsuarioRepository usuarioRepository,
        IPasswordHasher passwordHasher)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<UsuarioSummaryDto> Handle(
        CrearUsuarioCommand request,
        CancellationToken cancellationToken)
    {
        if (await _usuarioRepository.ExisteEmailAsync(request.Email, cancellationToken))
            throw new DocumentoDuplicadoException($"Ya existe un usuario con el email '{request.Email}'.");

        if (await _usuarioRepository.ExisteUsernameAsync(request.Username, cancellationToken))
            throw new DocumentoDuplicadoException($"Ya existe un usuario con el nombre de usuario '{request.Username}'.");

        var usuario = new Usuario
        {
            NombreCompleto = request.NombreCompleto,
            Email          = request.Email,
            Usuario1       = request.Username,
            PasswordHash   = _passwordHasher.Hashear(request.Password),
            IdRol          = request.IdRol,
            Activo         = true,
            FechaCreacion  = DateTime.UtcNow
        };

        var creado = await _usuarioRepository.AddAsync(usuario, cancellationToken);

        return new UsuarioSummaryDto(
            IdUsuario:      creado.IdUsuario,
            NombreCompleto: creado.NombreCompleto,
            Email:          creado.Email,
            Usuario:        creado.Usuario1,
            Rol:            ((RolEnum)creado.IdRol).ToString(),
            Activo:         creado.Activo,
            FechaCreacion:  creado.FechaCreacion);
    }
}
