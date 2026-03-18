using MediatR;

namespace RiskConsulting.Application.Contrapartes.Commands.ResetearPasswordContraparte;

public record ResetearPasswordContraparteCommand(
    int    IdRegister,
    string NuevoPassword) : IRequest;
