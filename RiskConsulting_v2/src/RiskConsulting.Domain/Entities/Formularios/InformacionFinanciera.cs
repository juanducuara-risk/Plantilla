namespace RiskConsulting.Domain.Entities.Formularios;

public class InformacionFinanciera
{
    public int IdInfoFinanciera { get; set; }
    public int IdFormulario { get; set; }
    public decimal? IngresosMensuales { get; set; }
    public decimal? EgresosMensuales { get; set; }
    public decimal? TotalActivos { get; set; }
    public decimal? TotalPasivos { get; set; }
    public decimal? Patrimonio { get; set; }
    public string? ActividadEconomica { get; set; }
    public string? FuenteIngresos { get; set; }
    public bool RealizaOperacionesMonedaExtranjera { get; set; }
    public string? MonedaExtranjera { get; set; }
    public decimal? MontoOperacionesME { get; set; }
    public bool RealizaOperacionesEfectivo { get; set; }
    public decimal? MontoOperacionesEfectivo { get; set; }

    // Navegación
    public FormularioDatosBasicos Formulario { get; set; } = null!;
}
