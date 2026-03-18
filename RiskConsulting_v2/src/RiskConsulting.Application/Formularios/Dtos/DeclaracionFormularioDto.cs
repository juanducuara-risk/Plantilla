using RiskConsulting.Domain.Entities.Declaraciones;

namespace RiskConsulting.Application.Formularios.Dtos;

public sealed record DeclaracionFormularioDto(
    int IdDeclaracionFormulario,
    int IdTipoDeclaracion,
    string Nombre,
    string Descripcion,
    bool Aceptada,
    DateTime? FechaAceptacion)
{
    public static DeclaracionFormularioDto FromEntity(DeclaracionFormulario e) =>
        new(e.IdDeclaracionFormulario, e.IdTipoDeclaracion,
            e.TipoDeclaracion.Titulo, e.TipoDeclaracion.Descripcion,
            e.Aceptada, e.FechaAceptacion);
}
