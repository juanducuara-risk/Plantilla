using Microsoft.EntityFrameworkCore;
using RiskConsulting.Domain.Entities.Scoring;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Infrastructure.Persistence.Repositories;

public class ScoringRepository : IScoringRepository
{
    private readonly ApplicationDbContext _context;

    public ScoringRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<ScoringRiesgo?> GetByFormularioAsync(int idFormulario, CancellationToken ct = default) =>
        _context.ScoringRiesgos.FirstOrDefaultAsync(s => s.IdFormulario == idFormulario, ct);

    public async Task UpsertAsync(ScoringRiesgo scoring, CancellationToken ct = default)
    {
        var existing = await _context.ScoringRiesgos
            .FirstOrDefaultAsync(s => s.IdFormulario == scoring.IdFormulario, ct);

        if (existing is null)
        {
            _context.ScoringRiesgos.Add(scoring);
        }
        else
        {
            existing.NacionalidadSAGRILAFT         = scoring.NacionalidadSAGRILAFT;
            existing.NacionalidadPTEE              = scoring.NacionalidadPTEE;
            existing.AnalisisPEPSAGRILAFT          = scoring.AnalisisPEPSAGRILAFT;
            existing.AnalisisPEPPTEE               = scoring.AnalisisPEPPTEE;
            existing.ListasInternacionalesSAGRILAFT = scoring.ListasInternacionalesSAGRILAFT;
            existing.ListasInternacionalesPTEE     = scoring.ListasInternacionalesPTEE;
            existing.PrensaNegativaSAGRILAFT       = scoring.PrensaNegativaSAGRILAFT;
            existing.PrensaNegativaPTEE            = scoring.PrensaNegativaPTEE;
            existing.ActividadEconomicaSAGRILAFT   = scoring.ActividadEconomicaSAGRILAFT;
            existing.ActividadEconomicaPTEE        = scoring.ActividadEconomicaPTEE;
            existing.AntiguedadSAGRILAFT          = scoring.AntiguedadSAGRILAFT;
            existing.AntiguedadPTEE               = scoring.AntiguedadPTEE;
            existing.TipoSociedadSAGRILAFT        = scoring.TipoSociedadSAGRILAFT;
            existing.TipoSociedadPTEE             = scoring.TipoSociedadPTEE;
            existing.CiudadSAGRILAFT              = scoring.CiudadSAGRILAFT;
            existing.CiudadPTEE                   = scoring.CiudadPTEE;
            existing.TotalSAGRILAFT               = scoring.TotalSAGRILAFT;
            existing.TotalPTEE                    = scoring.TotalPTEE;
            existing.TotalRiesgo                  = scoring.TotalRiesgo;
            existing.FechaCalculo                 = scoring.FechaCalculo;
        }

        await _context.SaveChangesAsync(ct);
    }
}
