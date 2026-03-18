using RiskConsulting.Domain.Entities.Formularios;

namespace RiskConsulting.Application.Formularios.Dtos;

public sealed record InformacionPepDto(
    int IdInfoPep,
    bool EsPep,
    string? CargoPep,
    string? EntidadPep,
    bool TieneFamiliaresPep,
    IReadOnlyList<FamiliarPepDto> Familiares)
{
    public static InformacionPepDto FromEntity(InformacionPep e) =>
        new(e.IdInfoPep, e.EsPep, e.CargoPep, e.EntidadPep, e.TieneFamiliaresPep,
            e.Familiares.Select(FamiliarPepDto.FromEntity).ToList());
}
