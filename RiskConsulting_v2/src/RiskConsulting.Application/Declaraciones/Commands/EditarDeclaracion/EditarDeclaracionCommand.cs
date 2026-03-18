using MediatR;
using RiskConsulting.Application.Declaraciones.Dtos;

namespace RiskConsulting.Application.Declaraciones.Commands.EditarDeclaracion;

public record EditarDeclaracionCommand(
    int    IdTipoDeclaracion,
    string Titulo,
    string Descripcion,
    bool   EsObligatoria,
    bool   Activa,
    int    Orden) : IRequest<TipoDeclaracionDto>;
