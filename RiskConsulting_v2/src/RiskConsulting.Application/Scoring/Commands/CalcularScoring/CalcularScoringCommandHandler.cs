using MediatR;
using RiskConsulting.Application.Scoring.Dtos;
using RiskConsulting.Domain.Entities.Scoring;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Scoring.Commands.CalcularScoring;

public class CalcularScoringCommandHandler : IRequestHandler<CalcularScoringCommand, ScoringResultDto>
{
    private readonly IScoringRepository    _scoringRepo;
    private readonly IFormularioRepository _formularioRepo;

    public CalcularScoringCommandHandler(
        IScoringRepository    scoringRepo,
        IFormularioRepository formularioRepo)
    {
        _scoringRepo    = scoringRepo;
        _formularioRepo = formularioRepo;
    }

    public async Task<ScoringResultDto> Handle(CalcularScoringCommand cmd, CancellationToken ct)
    {
        _ = await _formularioRepo.GetByIdAsync(cmd.IdFormulario, ct)
            ?? throw new NotFoundException("FORMULARIO_NOT_FOUND",
                $"No se encontró el formulario con Id {cmd.IdFormulario}.");

        var antiguedad = CalcularAntiguedad(cmd.MesesMercado);

        var dimensiones = new (string Factor, string Descripcion, ScoringDimensionDto Dim)[]
        {
            ("Nacionalidad",           "Riesgo por país de origen/domicilio",       cmd.Nacionalidad),
            ("Análisis PEP",           "Persona Expuesta Políticamente",            cmd.AnalisisPEP),
            ("Listas Internacionales", "Coincidencias en listas de control",        cmd.ListasInternacionales),
            ("Prensa Negativa",        "Menciones negativas en medios",             cmd.PrensaNegativa),
            ("Actividad Económica",    "Código CIIU de la actividad",               cmd.ActividadEconomica),
            ("Antigüedad",             "Tiempo en el mercado",                      antiguedad),
            ("Tipo Sociedad",          "Estructura societaria",                     cmd.TipoSociedad),
            ("Ciudad",                 "Riesgo por zona geográfica",                cmd.Ciudad),
        };

        int totalSagrilaft = dimensiones.Max(d => d.Dim.Sagrilaft);
        int totalPtee      = dimensiones.Max(d => d.Dim.Ptee);
        int totalRiesgo    = Math.Max(totalSagrilaft, totalPtee);

        var scoring = new ScoringRiesgo
        {
            IdFormulario                   = cmd.IdFormulario,
            NacionalidadSAGRILAFT         = cmd.Nacionalidad.Sagrilaft,
            NacionalidadPTEE              = cmd.Nacionalidad.Ptee,
            AnalisisPEPSAGRILAFT          = cmd.AnalisisPEP.Sagrilaft,
            AnalisisPEPPTEE               = cmd.AnalisisPEP.Ptee,
            ListasInternacionalesSAGRILAFT = cmd.ListasInternacionales.Sagrilaft,
            ListasInternacionalesPTEE     = cmd.ListasInternacionales.Ptee,
            PrensaNegativaSAGRILAFT       = cmd.PrensaNegativa.Sagrilaft,
            PrensaNegativaPTEE            = cmd.PrensaNegativa.Ptee,
            ActividadEconomicaSAGRILAFT   = cmd.ActividadEconomica.Sagrilaft,
            ActividadEconomicaPTEE        = cmd.ActividadEconomica.Ptee,
            AntiguedadSAGRILAFT          = antiguedad.Sagrilaft,
            AntiguedadPTEE               = antiguedad.Ptee,
            TipoSociedadSAGRILAFT        = cmd.TipoSociedad.Sagrilaft,
            TipoSociedadPTEE             = cmd.TipoSociedad.Ptee,
            CiudadSAGRILAFT              = cmd.Ciudad.Sagrilaft,
            CiudadPTEE                   = cmd.Ciudad.Ptee,
            TotalSAGRILAFT               = totalSagrilaft,
            TotalPTEE                    = totalPtee,
            TotalRiesgo                  = totalRiesgo,
            FechaCalculo                 = DateTime.UtcNow
        };

        await _scoringRepo.UpsertAsync(scoring, ct);

        return new ScoringResultDto
        {
            IdFormulario  = scoring.IdFormulario,
            PuntajeTotal  = totalRiesgo,
            NivelRiesgo   = NivelLabel(totalRiesgo),
            TotalSAGRILAFT = totalSagrilaft,
            TotalPTEE     = totalPtee,
            Factores      = dimensiones
                .Select(d => new FactorRiesgoDto(
                    d.Factor,
                    Math.Max(d.Dim.Sagrilaft, d.Dim.Ptee),
                    d.Descripcion))
                .ToList(),
            FechaCalculo  = scoring.FechaCalculo
        };
    }

    private static ScoringDimensionDto CalcularAntiguedad(int meses) =>
        meses < 6
            ? new((int)RiesgoEnum.Alto, (int)RiesgoEnum.Alto)
            : new((int)RiesgoEnum.Bajo, (int)RiesgoEnum.Bajo);

    private static string NivelLabel(int nivel) => nivel switch
    {
        (int)RiesgoEnum.Bajo    => "BAJO",
        (int)RiesgoEnum.Medio   => "MEDIO",
        (int)RiesgoEnum.Alto    => "ALTO",
        (int)RiesgoEnum.Critico => "MUY_ALTO",
        _                       => "N/A"
    };
}
