using RiskConsulting.Domain.Entities.Declaraciones;

namespace RiskConsulting.Domain.Entities.Formularios;

public class FormularioDatosBasicos
{
    public int IdFormulario { get; set; }
    public int IdTipoFormulario { get; set; }
    public int IdTipoPersona { get; set; }
    public int IdEstado { get; set; }
    public string Documento { get; set; } = string.Empty;
    public int IdTipoDocumento { get; set; }
    public int IdUsuarioCreador { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaModificacion { get; set; }
    public int? IdValidador { get; set; }
    public string? MotivoRechazo { get; set; }

    // Navegación
    public PersonaNatural? PersonaNatural { get; set; }
    public PersonaJuridica? PersonaJuridica { get; set; }
    public InformacionFinanciera? InformacionFinanciera { get; set; }
    public InformacionPep? InformacionPep { get; set; }
    public ICollection<Accionista> Accionistas { get; set; } = new List<Accionista>();
    public ICollection<DeclaracionFormulario> DeclaracionesFormulario { get; set; } = new List<DeclaracionFormulario>();
}
