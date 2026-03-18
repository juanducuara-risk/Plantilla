namespace RiskConsulting.API.Controllers.v1.Requests;

public record EditarDeclaracionRequest(
    string Titulo,
    string Descripcion,
    bool   EsObligatoria,
    bool   Activa,
    int    Orden);
