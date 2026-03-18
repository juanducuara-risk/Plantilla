namespace RiskConsulting.Application.Registro.Dtos;

public sealed record RegistroResultDto(
    int    IdUsuarioExterno,
    int    IdFormulario,
    string MensajeBienvenida);
