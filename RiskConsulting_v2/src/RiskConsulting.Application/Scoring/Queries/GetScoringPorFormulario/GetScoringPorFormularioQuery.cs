using MediatR;
using RiskConsulting.Application.Scoring.Dtos;

namespace RiskConsulting.Application.Scoring.Queries.GetScoringPorFormulario;

public record GetScoringPorFormularioQuery(int IdFormulario) : IRequest<ScoringRiesgoDto>;
