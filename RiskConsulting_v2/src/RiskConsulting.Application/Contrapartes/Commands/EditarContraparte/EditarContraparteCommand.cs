using MediatR;
using RiskConsulting.Application.Contrapartes.Dtos;

namespace RiskConsulting.Application.Contrapartes.Commands.EditarContraparte;

public record EditarContraparteCommand(
    int    IdRegister,
    string Nombres,
    string Apellidos,
    string Email) : IRequest<ContraparteDto>;
