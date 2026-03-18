using RiskConsulting.Domain.Entities.Formularios;
using RiskConsulting.Domain.Enums;

namespace RiskConsulting.Application.Formularios.Dtos;

public sealed record FormularioDetalleDto(
    int IdFormulario,
    string TipoFormulario,
    string TipoPersona,
    string Estado,
    string Documento,
    string TipoDocumento,
    string NombreCompleto,
    DateTime FechaCreacion,
    DateTime FechaUltimaModificacion,
    bool EsEditable,
    PersonaNaturalDto? PersonaNatural,
    PersonaJuridicaDto? PersonaJuridica,
    InformacionFinancieraDto? InformacionFinanciera,
    InformacionPepDto? InformacionPep,
    IReadOnlyList<AccionistaDto> Accionistas,
    IReadOnlyList<DeclaracionFormularioDto> Declaraciones,
    string? MotivoRechazo)
{
    public static FormularioDetalleDto FromEntity(FormularioDatosBasicos f) =>
        new(
            IdFormulario:          f.IdFormulario,
            TipoFormulario:        ((TipoFormularioEnum)f.IdTipoFormulario).ToString(),
            TipoPersona:           ((TipoPersonaEnum)f.IdTipoPersona).ToString(),
            Estado:                ((EstadoFormularioEnum)f.IdEstado).ToString(),
            Documento:             f.Documento,
            TipoDocumento:         f.IdTipoDocumento.ToString(),
            NombreCompleto:        BuildNombreCompleto(f),
            FechaCreacion:         f.FechaCreacion,
            FechaUltimaModificacion: f.FechaModificacion,
            EsEditable:            f.IdEstado == (int)EstadoFormularioEnum.Guardado ||
                                   f.IdEstado == (int)EstadoFormularioEnum.RevisionContraparte ||
                                   f.IdEstado == (int)EstadoFormularioEnum.Corregido,
            PersonaNatural:        f.PersonaNatural is not null
                                       ? PersonaNaturalDto.FromEntity(f.PersonaNatural)
                                       : null,
            PersonaJuridica:       f.PersonaJuridica is not null
                                       ? PersonaJuridicaDto.FromEntity(f.PersonaJuridica)
                                       : null,
            InformacionFinanciera: f.InformacionFinanciera is not null
                                       ? InformacionFinancieraDto.FromEntity(f.InformacionFinanciera)
                                       : null,
            InformacionPep:        f.InformacionPep is not null
                                       ? InformacionPepDto.FromEntity(f.InformacionPep)
                                       : null,
            Accionistas:           f.Accionistas.Select(AccionistaDto.FromEntity).ToList(),
            Declaraciones:         f.DeclaracionesFormulario.Select(DeclaracionFormularioDto.FromEntity).ToList(),
            MotivoRechazo:         f.MotivoRechazo);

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
