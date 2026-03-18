using RiskConsulting.Domain.Entities.Usuarios;

namespace RiskConsulting.Application.Contrapartes.Dtos;

public sealed record ContraparteDto(
    int    IdRegister,
    string Nombres,
    string Apellidos,
    string Identificacion,
    string Email,
    bool   Activo,
    DateTime FechaRegistro)
{
    public static ContraparteDto FromEntity(UsuarioExterno u) =>
        new(
            IdRegister:     u.IdRegister,
            Nombres:        u.Nombres,
            Apellidos:      u.Apellidos,
            Identificacion: u.Identificacion,
            Email:          u.Email,
            Activo:         u.Activo,
            FechaRegistro:  u.FechaRegistro);
}
