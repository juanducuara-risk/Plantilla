namespace RiskConsulting.API.Controllers.v1.Requests;

public record EditarContraparteRequest(
    string Nombres,
    string Apellidos,
    string Email);
