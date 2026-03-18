namespace RiskConsulting.Domain.Entities.Formularios;

public class HistorialEstadoFormulario
{
    public int IdHistorial { get; set; }
    public int IdFormulario { get; set; }
    public int EstadoAnterior { get; set; }
    public int EstadoNuevo { get; set; }
    public int? IdUsuario { get; set; }
    public string? NombreUsuario { get; set; }
    public DateTime FechaCambio { get; set; }
    public string? Observacion { get; set; }

    // Navegación
    public FormularioDatosBasicos Formulario { get; set; } = null!;
}
