namespace RiskConsulting.Domain.Entities.Scoring;

public class ScoringRiesgo
{
    public int  IdScoring    { get; set; }
    public int  IdFormulario { get; set; }

    // Dimensión: Nacionalidad
    public int NacionalidadSAGRILAFT { get; set; }
    public int NacionalidadPTEE      { get; set; }

    // Dimensión: Análisis PEP
    public int AnalisisPEPSAGRILAFT { get; set; }
    public int AnalisisPEPPTEE      { get; set; }

    // Dimensión: Listas Internacionales
    public int ListasInternacionalesSAGRILAFT { get; set; }
    public int ListasInternacionalesPTEE      { get; set; }

    // Dimensión: Prensa Negativa
    public int PrensaNegativaSAGRILAFT { get; set; }
    public int PrensaNegativaPTEE      { get; set; }

    // Dimensión: Actividad Económica
    public int ActividadEconomicaSAGRILAFT { get; set; }
    public int ActividadEconomicaPTEE      { get; set; }

    // Dimensión: Antigüedad
    public int AntiguedadSAGRILAFT { get; set; }
    public int AntiguedadPTEE      { get; set; }

    // Dimensión: Tipo Sociedad
    public int TipoSociedadSAGRILAFT { get; set; }
    public int TipoSociedadPTEE      { get; set; }

    // Dimensión: Ciudad
    public int CiudadSAGRILAFT { get; set; }
    public int CiudadPTEE      { get; set; }

    // Totales
    public int TotalSAGRILAFT { get; set; }
    public int TotalPTEE      { get; set; }
    public int TotalRiesgo    { get; set; }

    public DateTime FechaCalculo { get; set; }
}
