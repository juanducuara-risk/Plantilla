using Microsoft.EntityFrameworkCore;
using RiskConsulting.Domain.Entities.Formularios;
using RiskConsulting.Domain.Interfaces;
using RiskConsulting.Infrastructure.Persistence;

namespace RiskConsulting.Infrastructure.Persistence.Repositories;

public class FormularioRepository : IFormularioRepository
{
    private readonly ApplicationDbContext _context;

    public FormularioRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<FormularioDatosBasicos?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _context.FormulariosDatosBasicos
            .Include(x => x.PersonaNatural)
            .Include(x => x.PersonaJuridica)
            .Include(x => x.InformacionFinanciera)
            .Include(x => x.InformacionPep).ThenInclude(p => p!.Familiares)
            .Include(x => x.Accionistas)
            .Include(x => x.DeclaracionesFormulario).ThenInclude(d => d.TipoDeclaracion)
            .FirstOrDefaultAsync(x => x.IdFormulario == id, ct);
    }

    public async Task<IReadOnlyList<FormularioDatosBasicos>> GetByUsuarioAsync(int idUsuario, CancellationToken ct)
    {
        return await _context.FormulariosDatosBasicos
            .Where(x => x.IdUsuarioCreador == idUsuario)
            .OrderByDescending(x => x.FechaModificacion)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<FormularioDatosBasicos>> GetPendientesPorEstadoAsync(int idEstado, CancellationToken ct)
    {
        return await _context.FormulariosDatosBasicos
            .Include(x => x.PersonaNatural)
            .Include(x => x.PersonaJuridica)
            .Where(x => x.IdEstado == idEstado)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<FormularioDatosBasicos>> GetPaginadosAsync(
        int? idUsuario, int? idEstado, int page, int pageSize, CancellationToken ct)
    {
        var query = _context.FormulariosDatosBasicos
            .Include(x => x.PersonaNatural)
            .Include(x => x.PersonaJuridica)
            .AsQueryable();

        if (idUsuario.HasValue)
            query = query.Where(x => x.IdUsuarioCreador == idUsuario.Value);

        if (idEstado.HasValue)
            query = query.Where(x => x.IdEstado == idEstado.Value);

        return await query
            .OrderByDescending(x => x.FechaModificacion)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public async Task<bool> ExisteDocumentoActivoAsync(string documento, int idTipoFormulario, CancellationToken ct)
    {
        const int estadoRechazado = 8;

        return await _context.FormulariosDatosBasicos
            .AnyAsync(x =>
                x.Documento == documento &&
                x.IdTipoFormulario == idTipoFormulario &&
                x.IdEstado != estadoRechazado, ct);
    }

    public async Task<FormularioDatosBasicos> AddAsync(FormularioDatosBasicos formulario, CancellationToken ct)
    {
        _context.FormulariosDatosBasicos.Add(formulario);
        await _context.SaveChangesAsync(ct);
        return formulario;
    }

    public async Task UpdateAsync(FormularioDatosBasicos formulario, CancellationToken ct)
    {
        _context.FormulariosDatosBasicos.Update(formulario);
        await _context.SaveChangesAsync(ct);
    }
}
