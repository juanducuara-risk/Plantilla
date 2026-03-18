using MediatR;

namespace RiskConsulting.Application.Contrapartes.Commands.ToggleActivoContraparte;

public record ToggleActivoContraparteCommand(int IdRegister) : IRequest;
