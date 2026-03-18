namespace RiskConsulting.Domain.Entities.Formularios;

public class PersonaJuridica
{
    public int IdPersonaJuridica { get; set; }
    public int IdFormulario { get; set; }
    public string RazonSocial { get; set; } = string.Empty;
    public string? NombreComercial { get; set; }
    public DateTime? FechaConstitucion { get; set; }
    public int? IdPaisConstitucion { get; set; }
    public int? IdCiiu { get; set; }
    public string? TipoSociedad { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string? DireccionPrincipal { get; set; }

    // Navegación
    public FormularioDatosBasicos Formulario { get; set; } = null!;
}
