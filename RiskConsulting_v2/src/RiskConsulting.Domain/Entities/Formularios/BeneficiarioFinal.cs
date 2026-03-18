namespace RiskConsulting.Domain.Entities.Formularios;

public class BeneficiarioFinal
{
    public int IdBeneficiario { get; set; }
    public int IdFormulario { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public int IdTipoDocumento { get; set; }
    public decimal PorcentajeControl { get; set; }

    // Navegación
    public FormularioDatosBasicos Formulario { get; set; } = null!;
}
