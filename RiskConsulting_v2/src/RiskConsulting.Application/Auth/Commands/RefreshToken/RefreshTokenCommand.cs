using MediatR;
using RiskConsulting.Application.Auth.Dtos;

namespace RiskConsulting.Application.Auth.Commands.RefreshToken;

public record RefreshTokenCommand(
    string AccessTokenExpirado,
    string RefreshToken) : IRequest<AuthResponseDto>;
