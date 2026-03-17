using MediatR;

namespace RiskConsulting.Application.Usuarios.Commands.CambiarContrasenia;

public record CambiarContraseniaCommand(
    int IdUsuario,
    string ContraseniaActual,
    string ContraseniaNueva) : IRequest;
