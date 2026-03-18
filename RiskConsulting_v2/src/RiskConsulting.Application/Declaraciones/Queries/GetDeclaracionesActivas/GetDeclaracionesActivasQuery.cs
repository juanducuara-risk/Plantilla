using MediatR;
using RiskConsulting.Application.Declaraciones.Dtos;

namespace RiskConsulting.Application.Declaraciones.Queries.GetDeclaracionesActivas;

public record GetDeclaracionesActivasQuery : IRequest<List<TipoDeclaracionDto>>;
