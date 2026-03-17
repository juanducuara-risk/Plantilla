using RiskConsulting.Domain.Entities.Scoring;

namespace RiskConsulting.Domain.Interfaces;

public interface IScoringRepository
{
    Task<ScoringRiesgo?> GetByFormularioAsync(int idFormulario, CancellationToken ct = default);
    Task UpsertAsync(ScoringRiesgo scoring, CancellationToken ct = default);
}
