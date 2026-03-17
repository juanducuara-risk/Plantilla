using MediatR;
using RiskConsulting.Application.Usuarios.Dtos;

namespace RiskConsulting.Application.Usuarios.Commands.CrearUsuario;

public record CrearUsuarioCommand(
    string NombreCompleto,
    string Email,
    string Username,
    string Password,
    int IdRol) : IRequest<UsuarioSummaryDto>;
