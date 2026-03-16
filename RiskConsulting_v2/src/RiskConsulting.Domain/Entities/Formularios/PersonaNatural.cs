namespace RiskConsulting.Domain.Entities.Formularios;

public class PersonaNatural
{
    public int IdPersonaNatural { get; set; }
    public int IdFormulario { get; set; }
    public string PrimerNombre { get; set; } = string.Empty;
    public string? SegundoNombre { get; set; }
    public string PrimerApellido { get; set; } = string.Empty;
    public string? SegundoApellido { get; set; }
    public DateTime FechaNacimiento { get; set; }
    public string? LugarNacimiento { get; set; }
    public int? IdPaisNacionalidad { get; set; }
    public int? IdEstadoCivil { get; set; }
    public int? IdProfesion { get; set; }
    public string? Cargo { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }

    // Navegación
    public FormularioDatosBasicos Formulario { get; set; } = null!;
}
