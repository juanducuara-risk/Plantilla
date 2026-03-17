namespace RiskConsulting.Application.Scoring.Dtos;

public class ScoringResultDto
{
    public int    IdFormulario  { get; init; }
    public int    PuntajeTotal  { get; init; }
    public string NivelRiesgo   { get; init; } = string.Empty;
    public int    TotalSAGRILAFT { get; init; }
    public int    TotalPTEE     { get; init; }
    public IReadOnlyList<FactorRiesgoDto> Factores { get; init; } = [];
    public DateTime FechaCalculo { get; init; }
}
