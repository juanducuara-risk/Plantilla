using MediatR;
using RiskConsulting.Application.Auth.Dtos;

namespace RiskConsulting.Application.Auth.Commands.Login;

public record LoginCommand(
    string UsuarioOIdentificacion,
    string Password) : IRequest<AuthResponseDto>;
