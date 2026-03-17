namespace RiskConsulting.API.Controllers.v1.Requests;

public sealed record CambiarContraseniaRequest(
    string ContraseniaActual,
    string ContraseniaNueva);
