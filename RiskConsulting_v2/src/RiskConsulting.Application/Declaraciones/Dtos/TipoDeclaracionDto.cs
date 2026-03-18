using RiskConsulting.Domain.Entities.Declaraciones;

namespace RiskConsulting.Application.Declaraciones.Dtos;

public sealed record TipoDeclaracionDto(
    int    IdTipoDeclaracion,
    string Titulo,
    string Descripcion,
    bool   EsObligatoria,
    bool   Activa,
    int    Orden)
{
    public static TipoDeclaracionDto FromEntity(TipoDeclaracion d) =>
        new(d.IdTipoDeclaracion, d.Titulo, d.Descripcion, d.EsObligatoria, d.Activa, d.Orden);
}
