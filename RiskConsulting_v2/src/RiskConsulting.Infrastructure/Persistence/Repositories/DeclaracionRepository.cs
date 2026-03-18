using Microsoft.EntityFrameworkCore;
using RiskConsulting.Domain.Entities.Declaraciones;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Infrastructure.Persistence.Repositories;

public class DeclaracionRepository : IDeclaracionRepository
{
    private readonly ApplicationDbContext _context;

    public DeclaracionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<TipoDeclaracion>> GetActivasAsync(CancellationToken ct)
    {
        return await _context.TiposDeclaracion
            .Where(d => d.Activa)
            .OrderBy(d => d.Orden)
            .ToListAsync(ct);
    }

    public async Task<TipoDeclaracion?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _context.TiposDeclaracion.FindAsync([id], ct);
    }

    public async Task<TipoDeclaracion> AddAsync(TipoDeclaracion declaracion, CancellationToken ct)
    {
        _context.TiposDeclaracion.Add(declaracion);
        await _context.SaveChangesAsync(ct);
        return declaracion;
    }

    public async Task UpdateAsync(TipoDeclaracion declaracion, CancellationToken ct)
    {
        _context.TiposDeclaracion.Update(declaracion);
        await _context.SaveChangesAsync(ct);
    }

    public async Task AddDeclaracionFormularioAsync(DeclaracionFormulario declaracion, CancellationToken ct)
    {
        _context.DeclaracionesFormulario.Add(declaracion);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<DeclaracionFormulario>> GetByFormularioAsync(
        int idFormulario, CancellationToken ct)
    {
        return await _context.DeclaracionesFormulario
            .Include(d => d.TipoDeclaracion)
            .Where(d => d.IdFormulario == idFormulario)
            .ToListAsync(ct);
    }
}
