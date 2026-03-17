namespace RiskConsulting.Application.Scoring.Dtos;

public class ScoringRiesgoDto
{
    public int IdFormulario { get; init; }

    public ScoringDimensionDto Nacionalidad           { get; init; } = null!;
    public ScoringDimensionDto AnalisisPEP            { get; init; } = null!;
    public ScoringDimensionDto ListasInternacionales  { get; init; } = null!;
    public ScoringDimensionDto PrensaNegativa         { get; init; } = null!;
    public ScoringDimensionDto ActividadEconomica     { get; init; } = null!;
    public ScoringDimensionDto Antiguedad             { get; init; } = null!;
    public ScoringDimensionDto TipoSociedad           { get; init; } = null!;
    public ScoringDimensionDto Ciudad                 { get; init; } = null!;

    public int     TotalSAGRILAFT { get; init; }
    public int     TotalPTEE      { get; init; }
    public int     TotalRiesgo    { get; init; }
    public string  NivelRiesgo    { get; init; } = string.Empty;
    public DateTime FechaCalculo  { get; init; }
}
