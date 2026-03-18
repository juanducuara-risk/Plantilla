namespace RiskConsulting.API.Controllers.v1.Requests;

public sealed record AutoGuardarFormularioRequest(
    // Persona Natural
    string?   PrimerNombre        = null,
    string?   SegundoNombre       = null,
    string?   PrimerApellido      = null,
    string?   SegundoApellido     = null,
    DateTime? FechaNacimiento     = null,
    string?   LugarNacimiento     = null,
    int?      IdPaisNacionalidad  = null,
    int?      IdEstadoCivil       = null,
    int?      IdProfesion         = null,
    string?   Cargo               = null,
    string?   EmailPersona        = null,
    string?   Telefono            = null,
    // Persona Jurídica
    string?   RazonSocial         = null,
    string?   NombreComercial     = null,
    DateTime? FechaConstitucion   = null,
    int?      IdPaisConstitucion  = null,
    int?      IdCiiu              = null,
    string?   TipoSociedad        = null,
    string?   EmailJuridica       = null,
    string?   TelefonoJuridico    = null,
    string?   DireccionPrincipal  = null,
    // Información Financiera
    decimal?  IngresosMensuales               = null,
    decimal?  EgresosMensuales                = null,
    decimal?  TotalActivos                    = null,
    decimal?  TotalPasivos                    = null,
    decimal?  Patrimonio                      = null,
    string?   ActividadEconomica              = null,
    string?   FuenteIngresos                  = null,
    bool?     RealizaOperacionesMonedaExtranjera = null,
    string?   MonedaExtranjera                = null,
    decimal?  MontoOperacionesME              = null,
    bool?     RealizaOperacionesEfectivo      = null,
    decimal?  MontoOperacionesEfectivo        = null,
    // Información PEP
    bool?     EsPep               = null,
    string?   CargoPep            = null,
    string?   EntidadPep          = null,
    bool?     TieneFamiliaresPep  = null
);
