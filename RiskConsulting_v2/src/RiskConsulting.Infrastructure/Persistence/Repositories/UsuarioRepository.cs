using Microsoft.EntityFrameworkCore;
using RiskConsulting.Domain.Entities.Usuarios;
using RiskConsulting.Domain.Interfaces;
using RiskConsulting.Infrastructure.Persistence;

namespace RiskConsulting.Infrastructure.Persistence.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly ApplicationDbContext _context;

    public UsuarioRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> GetByUsuarioNameAsync(string username, CancellationToken ct)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(x =>
                x.Usuario1.ToLower() == username.ToLower(), ct);
    }

    public async Task<UsuarioExterno?> GetByIdentificacionAsync(string identificacion, CancellationToken ct)
    {
        return await _context.UsuariosExternos
            .FirstOrDefaultAsync(x => x.Identificacion == identificacion, ct);
    }

    public async Task<IReadOnlyList<Usuario>> GetAllPaginadosAsync(int page, int pageSize, CancellationToken ct)
    {
        return await _context.Usuarios
            .OrderBy(x => x.NombreCompleto)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public async Task<int> GetTotalCountAsync(CancellationToken ct)
    {
        return await _context.Usuarios.CountAsync(ct);
    }

    public async Task<Usuario> AddAsync(Usuario usuario, CancellationToken ct)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync(ct);
        return usuario;
    }

    public async Task UpdateAsync(Usuario usuario, CancellationToken ct)
    {
        _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync(ct);
    }
}
