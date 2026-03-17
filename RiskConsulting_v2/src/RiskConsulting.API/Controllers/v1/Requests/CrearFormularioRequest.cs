namespace RiskConsulting.API.Controllers.v1.Requests;

public sealed record CrearFormularioRequest(
    int IdTipoFormulario,
    int IdTipoPersona,
    string Documento,
    int IdTipoDocumento);
