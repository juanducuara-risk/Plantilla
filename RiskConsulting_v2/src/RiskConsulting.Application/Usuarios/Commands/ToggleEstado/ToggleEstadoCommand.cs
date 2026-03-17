using MediatR;

namespace RiskConsulting.Application.Usuarios.Commands.ToggleEstado;

public record ToggleEstadoCommand(int IdUsuario) : IRequest;
