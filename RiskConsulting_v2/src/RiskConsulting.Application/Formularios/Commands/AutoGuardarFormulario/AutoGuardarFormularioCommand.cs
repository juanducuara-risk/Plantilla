using MediatR;
using RiskConsulting.Application.Formularios.Dtos;

namespace RiskConsulting.Application.Formularios.Commands.AutoGuardarFormulario;

public record AutoGuardarFormularioCommand(
    int IdFormulario,
    int IdUsuario,
    // Persona Natural (todos opcionales)
    string? PrimerNombre,
    string? SegundoNombre,
    string? PrimerApellido,
    string? SegundoApellido,
    DateTime? FechaNacimiento,
    string? LugarNacimiento,
    int? IdPaisNacionalidad,
    int? IdEstadoCivil,
    int? IdProfesion,
    string? Cargo,
    string? EmailPersona,
    string? Telefono,
    // Persona Jurídica (todos opcionales)
    string? RazonSocial,
    string? NombreComercial,
    DateTime? FechaConstitucion,
    int? IdPaisConstitucion,
    int? IdCiiu,
    string? TipoSociedad,
    string? EmailJuridica,
    string? TelefonoJuridico,
    string? DireccionPrincipal,
    // Información Financiera (todos opcionales)
    decimal? IngresosMensuales,
    decimal? EgresosMensuales,
    decimal? TotalActivos,
    decimal? TotalPasivos,
    decimal? Patrimonio,
    string? ActividadEconomica,
    string? FuenteIngresos,
    bool? RealizaOperacionesMonedaExtranjera,
    string? MonedaExtranjera,
    decimal? MontoOperacionesME,
    bool? RealizaOperacionesEfectivo,
    decimal? MontoOperacionesEfectivo,
    // Información PEP (todos opcionales)
    bool? EsPep,
    string? CargoPep,
    string? EntidadPep,
    bool? TieneFamiliaresPep
) : IRequest<FormularioSummaryDto>;
