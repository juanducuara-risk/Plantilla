namespace RiskConsulting.Application.Auth.Dtos;

public sealed record UsuarioPerfilDto(
    int IdUsuario,
    string NombreCompleto,
    string Email,
    string Rol,
    bool EsUsuarioInterno);
