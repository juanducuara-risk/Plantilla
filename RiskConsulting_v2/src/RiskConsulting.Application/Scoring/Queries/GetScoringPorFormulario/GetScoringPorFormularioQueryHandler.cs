using MediatR;
using RiskConsulting.Application.Scoring.Dtos;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Scoring.Queries.GetScoringPorFormulario;

public class GetScoringPorFormularioQueryHandler
    : IRequestHandler<GetScoringPorFormularioQuery, ScoringRiesgoDto>
{
    private readonly IScoringRepository _repo;

    public GetScoringPorFormularioQueryHandler(IScoringRepository repo)
    {
        _repo = repo;
    }

    public async Task<ScoringRiesgoDto> Handle(GetScoringPorFormularioQuery query, CancellationToken ct)
    {
        var s = await _repo.GetByFormularioAsync(query.IdFormulario, ct)
            ?? throw new NotFoundException("SCORING_NOT_FOUND",
                $"No existe scoring calculado para el formulario {query.IdFormulario}.");

        return new ScoringRiesgoDto
        {
            IdFormulario          = s.IdFormulario,
            Nacionalidad          = new(s.NacionalidadSAGRILAFT,          s.NacionalidadPTEE),
            AnalisisPEP           = new(s.AnalisisPEPSAGRILAFT,           s.AnalisisPEPPTEE),
            ListasInternacionales = new(s.ListasInternacionalesSAGRILAFT,  s.ListasInternacionalesPTEE),
            PrensaNegativa        = new(s.PrensaNegativaSAGRILAFT,         s.PrensaNegativaPTEE),
            ActividadEconomica    = new(s.ActividadEconomicaSAGRILAFT,     s.ActividadEconomicaPTEE),
            Antiguedad            = new(s.AntiguedadSAGRILAFT,            s.AntiguedadPTEE),
            TipoSociedad          = new(s.TipoSociedadSAGRILAFT,          s.TipoSociedadPTEE),
            Ciudad                = new(s.CiudadSAGRILAFT,                s.CiudadPTEE),
            TotalSAGRILAFT        = s.TotalSAGRILAFT,
            TotalPTEE             = s.TotalPTEE,
            TotalRiesgo           = s.TotalRiesgo,
            NivelRiesgo           = s.TotalRiesgo switch
            {
                (int)RiesgoEnum.Bajo    => "BAJO",
                (int)RiesgoEnum.Medio   => "MEDIO",
                (int)RiesgoEnum.Alto    => "ALTO",
                (int)RiesgoEnum.Critico => "CRITICO",
                _                       => "N/A"
            },
            FechaCalculo = s.FechaCalculo
        };
    }
}
