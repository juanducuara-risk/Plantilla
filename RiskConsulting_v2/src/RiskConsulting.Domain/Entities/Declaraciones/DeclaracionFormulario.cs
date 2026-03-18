namespace RiskConsulting.Domain.Entities.Declaraciones;

public class DeclaracionFormulario
{
    public int IdDeclaracionFormulario { get; set; }
    public int IdFormulario { get; set; }
    public int IdTipoDeclaracion { get; set; }
    public bool Aceptada { get; set; }
    public DateTime? FechaAceptacion { get; set; }

    // Navegación
    public TipoDeclaracion TipoDeclaracion { get; set; } = null!;
}
