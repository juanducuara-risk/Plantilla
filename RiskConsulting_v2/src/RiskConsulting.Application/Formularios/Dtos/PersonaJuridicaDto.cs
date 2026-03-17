using RiskConsulting.Domain.Entities.Formularios;

namespace RiskConsulting.Application.Formularios.Dtos;

public sealed record PersonaJuridicaDto(
    string RazonSocial,
    string? NombreComercial,
    string? FechaConstitucion,
    string? Email,
    string? Telefono,
    string? DireccionPrincipal)
{
    public static PersonaJuridicaDto FromEntity(PersonaJuridica e) =>
        new(
            RazonSocial:       e.RazonSocial,
            NombreComercial:   e.NombreComercial,
            FechaConstitucion: e.FechaConstitucion?.ToString("yyyy-MM-dd"),
            Email:             e.Email,
            Telefono:          e.Telefono,
            DireccionPrincipal: e.DireccionPrincipal);
}
