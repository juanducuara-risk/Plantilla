using MediatR;

namespace RiskConsulting.Application.Declaraciones.Commands.AceptarDeclaraciones;

public record AceptarDeclaracionesCommand(
    int        IdFormulario,
    int        IdUsuario,
    List<int>  IdsDeclaraciones) : IRequest;
