namespace RiskConsulting.API.Controllers.v1.Requests;

public record CrearDeclaracionRequest(
    string Titulo,
    string Descripcion,
    bool   EsObligatoria,
    int    Orden);
