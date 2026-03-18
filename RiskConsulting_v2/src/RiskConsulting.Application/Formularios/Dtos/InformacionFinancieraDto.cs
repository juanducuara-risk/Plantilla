using RiskConsulting.Domain.Entities.Formularios;

namespace RiskConsulting.Application.Formularios.Dtos;

public sealed record InformacionFinancieraDto(
    int IdInfoFinanciera,
    decimal? IngresosMensuales,
    decimal? EgresosMensuales,
    decimal? TotalActivos,
    decimal? TotalPasivos,
    decimal? Patrimonio,
    string? ActividadEconomica,
    string? FuenteIngresos,
    bool RealizaOperacionesMonedaExtranjera,
    string? MonedaExtranjera,
    decimal? MontoOperacionesME,
    bool RealizaOperacionesEfectivo,
    decimal? MontoOperacionesEfectivo)
{
    public static InformacionFinancieraDto FromEntity(InformacionFinanciera e) =>
        new(e.IdInfoFinanciera, e.IngresosMensuales, e.EgresosMensuales,
            e.TotalActivos, e.TotalPasivos, e.Patrimonio,
            e.ActividadEconomica, e.FuenteIngresos,
            e.RealizaOperacionesMonedaExtranjera, e.MonedaExtranjera, e.MontoOperacionesME,
            e.RealizaOperacionesEfectivo, e.MontoOperacionesEfectivo);
}
