namespace RiskConsulting.Domain.Entities.Formularios;

public class Accionista
{
    public int IdAccionista { get; set; }
    public int IdFormulario { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public int IdTipoDocumento { get; set; }
    public decimal PorcentajeParticipacion { get; set; }
    public bool EsRepresentanteLegal { get; set; }
    public string? Cargo { get; set; }

    // Navegación
    public FormularioDatosBasicos Formulario { get; set; } = null!;
}
