namespace RiskConsulting.Domain.Entities.Formularios;

public class InformacionPep
{
    public int IdInfoPep { get; set; }
    public int IdFormulario { get; set; }
    public bool EsPep { get; set; }
    public string? CargoPep { get; set; }
    public string? EntidadPep { get; set; }
    public bool TieneFamiliaresPep { get; set; }

    // Navegación
    public ICollection<FamiliarPep> Familiares { get; set; } = new List<FamiliarPep>();
    public FormularioDatosBasicos Formulario { get; set; } = null!;
}
