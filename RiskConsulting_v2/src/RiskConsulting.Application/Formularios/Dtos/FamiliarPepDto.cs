using RiskConsulting.Domain.Entities.Formularios;

namespace RiskConsulting.Application.Formularios.Dtos;

public sealed record FamiliarPepDto(
    int IdFamiliarPep,
    string NombreCompleto,
    string Documento,
    string Parentesco,
    string? CargoPep)
{
    public static FamiliarPepDto FromEntity(FamiliarPep e) =>
        new(e.IdFamiliarPep, e.NombreCompleto, e.Documento, e.Parentesco, e.CargoPep);
}
