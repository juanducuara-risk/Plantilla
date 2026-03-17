namespace RiskConsulting.Application.Common.Models;

public class InspektorResultadoDto
{
    public string        Documento        { get; init; } = string.Empty;
    public string        NombreCompleto   { get; init; } = string.Empty;
    public bool          ApareceEnListas  { get; init; }
    public List<string>  ListasEncontradas { get; init; } = [];
    public DateTime      FechaConsulta    { get; init; }
}
