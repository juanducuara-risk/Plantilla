using RiskConsulting.Domain.Entities.Formularios;

namespace RiskConsulting.Application.Formularios.Dtos;

public sealed record PersonaNaturalDto(
    string PrimerNombre,
    string? SegundoNombre,
    string PrimerApellido,
    string? SegundoApellido,
    string NombreCompleto,
    string FechaNacimiento,
    string? Cargo,
    string? Email,
    string? Telefono)
{
    public static PersonaNaturalDto FromEntity(PersonaNatural e) =>
        new(
            PrimerNombre:   e.PrimerNombre,
            SegundoNombre:  e.SegundoNombre,
            PrimerApellido: e.PrimerApellido,
            SegundoApellido: e.SegundoApellido,
            NombreCompleto: BuildNombreCompleto(e),
            FechaNacimiento: e.FechaNacimiento.ToString("yyyy-MM-dd"),
            Cargo:     e.Cargo,
            Email:     e.Email,
            Telefono:  e.Telefono);

    private static string BuildNombreCompleto(PersonaNatural e) =>
        string.Join(" ",
            new[] { e.PrimerNombre, e.SegundoNombre, e.PrimerApellido, e.SegundoApellido }
            .Where(s => !string.IsNullOrWhiteSpace(s)));
}
