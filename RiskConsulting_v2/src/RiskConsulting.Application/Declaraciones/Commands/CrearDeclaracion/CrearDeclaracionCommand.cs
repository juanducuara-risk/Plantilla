using MediatR;
using RiskConsulting.Application.Declaraciones.Dtos;

namespace RiskConsulting.Application.Declaraciones.Commands.CrearDeclaracion;

public record CrearDeclaracionCommand(
    string Titulo,
    string Descripcion,
    bool   EsObligatoria,
    int    Orden) : IRequest<TipoDeclaracionDto>;
