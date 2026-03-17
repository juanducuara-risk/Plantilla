using RiskConsulting.Application.Scoring.Dtos;

namespace RiskConsulting.API.Controllers.v1;

public class CalcularScoringRequest
{
    public int IdFormulario  { get; set; }
    public int MesesMercado  { get; set; }

    public ScoringDimensionDto Nacionalidad           { get; set; } = new(1, 1);
    public ScoringDimensionDto AnalisisPEP            { get; set; } = new(1, 1);
    public ScoringDimensionDto ListasInternacionales  { get; set; } = new(1, 1);
    public ScoringDimensionDto PrensaNegativa         { get; set; } = new(1, 1);
    public ScoringDimensionDto ActividadEconomica     { get; set; } = new(1, 1);
    public ScoringDimensionDto TipoSociedad           { get; set; } = new(1, 1);
    public ScoringDimensionDto Ciudad                 { get; set; } = new(1, 1);
}
