using Microsoft.EntityFrameworkCore;
using RiskConsulting.Domain.Entities.Formularios;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Infrastructure.Persistence.Repositories;

public class HistorialFormularioRepository : IHistorialFormularioRepository
{
    private readonly ApplicationDbContext _context;

    public HistorialFormularioRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(HistorialEstadoFormulario historial, CancellationToken ct)
    {
        _context.HistorialEstados.Add(historial);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<HistorialEstadoFormulario>> GetByFormularioAsync(
        int idFormulario, CancellationToken ct)
    {
        return await _context.HistorialEstados
            .Where(h => h.IdFormulario == idFormulario)
            .OrderBy(h => h.FechaCambio)
            .ToListAsync(ct);
    }
}
