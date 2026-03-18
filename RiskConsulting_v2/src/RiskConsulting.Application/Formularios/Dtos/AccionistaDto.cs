using RiskConsulting.Domain.Entities.Formularios;

namespace RiskConsulting.Application.Formularios.Dtos;

public sealed record AccionistaDto(
    int IdAccionista,
    string NombreCompleto,
    string Documento,
    int IdTipoDocumento,
    decimal PorcentajeParticipacion,
    bool EsRepresentanteLegal,
    string? Cargo)
{
    public static AccionistaDto FromEntity(Accionista e) =>
        new(e.IdAccionista, e.NombreCompleto, e.Documento, e.IdTipoDocumento,
            e.PorcentajeParticipacion, e.EsRepresentanteLegal, e.Cargo);
}
