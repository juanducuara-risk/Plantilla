namespace RiskConsulting.Domain.Entities.Formularios;

public class FamiliarPep
{
    public int IdFamiliarPep { get; set; }
    public int IdInfoPep { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public string Parentesco { get; set; } = string.Empty;
    public string? CargoPep { get; set; }

    // Navegación
    public InformacionPep InformacionPep { get; set; } = null!;
}
