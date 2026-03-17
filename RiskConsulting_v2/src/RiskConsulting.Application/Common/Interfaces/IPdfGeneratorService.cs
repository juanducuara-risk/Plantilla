using RiskConsulting.Application.Formularios.Dtos;
using RiskConsulting.Application.Scoring.Dtos;

namespace RiskConsulting.Application.Common.Interfaces;

public interface IPdfGeneratorService
{
    Task<byte[]> GenerarReporteScoringAsync(
        ScoringResultDto      scoring,
        FormularioDetalleDto  formulario,
        CancellationToken     ct = default);
}
