using RiskConsulting.Domain.Entities.Formularios;
using RiskConsulting.Domain.Enums;

namespace RiskConsulting.Application.Formularios.Dtos;

public sealed record FormularioSummaryDto(
    int IdFormulario,
    string TipoFormulario,
    string TipoPersona,
    string Estado,
    string Documento,
    string TipoDocumento,
    string NombreCompleto,
    DateTime FechaCreacion,
    DateTime FechaUltimaModificacion)
{
    public static FormularioSummaryDto FromEntity(FormularioDatosBasicos f) =>
        new(
            IdFormulario:          f.IdFormulario,
            TipoFormulario:        ((TipoFormularioEnum)f.IdTipoFormulario).ToString(),
            TipoPersona:           ((TipoPersonaEnum)f.IdTipoPersona).ToString(),
            Estado:                ((EstadoFormularioEnum)f.IdEstado).ToString(),
            Documento:             f.Documento,
            TipoDocumento:         f.IdTipoDocumento.ToString(),
            NombreCompleto:        BuildNombreCompleto(f),
            FechaCreacion:         f.FechaCreacion,
            FechaUltimaModificacion: f.FechaModificacion);

    private static string BuildNombreCompleto(FormularioDatosBasicos f)
    {
        if (f.IdTipoPersona == (int)TipoPersonaEnum.Natural && f.PersonaNatural is not null)
            return string.Join(" ",
                new[] { f.PersonaNatural.PrimerNombre, f.PersonaNatural.SegundoNombre,
                        f.PersonaNatural.PrimerApellido, f.PersonaNatural.SegundoApellido }
                .Where(s => !string.IsNullOrWhiteSpace(s)));

        if (f.IdTipoPersona == (int)TipoPersonaEnum.Juridica && f.PersonaJuridica is not null)
            return f.PersonaJuridica.RazonSocial;

        return string.Empty;
    }
}
