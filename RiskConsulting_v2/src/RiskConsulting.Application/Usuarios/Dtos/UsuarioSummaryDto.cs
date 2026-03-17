namespace RiskConsulting.Application.Usuarios.Dtos;

public record UsuarioSummaryDto(
    int IdUsuario,
    string NombreCompleto,
    string Email,
    string Usuario,
    string Rol,
    bool Activo,
    DateTime FechaCreacion);
