using MediatR;
using RiskConsulting.Application.Contrapartes.Dtos;

namespace RiskConsulting.Application.Contrapartes.Queries.GetContrapartesPaginadas;

public record GetContrapartesPaginadasQuery(
    int     Page,
    int     PageSize,
    string? Filtro) : IRequest<ContrapartesPaginadasResult>;
