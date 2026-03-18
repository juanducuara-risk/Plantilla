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

    public async Task<Usuario?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _context.Usuarios.FindAsync([id], ct);
    }

    public async Task<IReadOnlyList<Usuario>> GetAllPaginadosAsync(int page, int pageSize, string? filtro, CancellationToken ct)
    {
        var query = _context.Usuarios.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
            query = query.Where(u =>
                u.NombreCompleto.Contains(filtro) ||
                u.Email.Contains(filtro) ||
                u.Usuario1.Contains(filtro));

        return await query
            .OrderBy(x => x.NombreCompleto)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public async Task<int> GetTotalCountAsync(string? filtro, CancellationToken ct)
    {
        var query = _context.Usuarios.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
            query = query.Where(u =>
                u.NombreCompleto.Contains(filtro) ||
                u.Email.Contains(filtro) ||
                u.Usuario1.Contains(filtro));

        return await query.CountAsync(ct);
    }

    public async Task<bool> ExisteEmailAsync(string email, CancellationToken ct)
    {
        return await _context.Usuarios.AnyAsync(u => u.Email == email, ct);
    }

    public async Task<bool> ExisteUsernameAsync(string username, CancellationToken ct)
    {
        return await _context.Usuarios.AnyAsync(u => u.Usuario1 == username, ct);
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

    public async Task<UsuarioExterno> AddUsuarioExternoAsync(UsuarioExterno usuarioExterno, CancellationToken ct)
    {
        _context.UsuariosExternos.Add(usuarioExterno);
        await _context.SaveChangesAsync(ct);
        return usuarioExterno;
    }

    public async Task UpdateUsuarioExternoAsync(UsuarioExterno usuarioExterno, CancellationToken ct)
    {
        _context.UsuariosExternos.Update(usuarioExterno);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<bool> ExisteEmailExternoAsync(string email, CancellationToken ct)
    {
        return await _context.UsuariosExternos.AnyAsync(u => u.Email == email, ct);
    }

    public async Task<UsuarioExterno?> GetExternoByIdAsync(int id, CancellationToken ct)
    {
        return await _context.UsuariosExternos.FindAsync([id], ct);
    }

    public async Task<IReadOnlyList<UsuarioExterno>> GetExternosPaginadosAsync(
        int page, int pageSize, string? filtro, CancellationToken ct)
    {
        var query = _context.UsuariosExternos.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
            query = query.Where(u =>
                u.Nombres.Contains(filtro) ||
                u.Email.Contains(filtro) ||
                u.Identificacion.Contains(filtro));

        return await query
            .OrderBy(u => u.Nombres)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public async Task<int> GetExternosTotalCountAsync(string? filtro, CancellationToken ct)
    {
        var query = _context.UsuariosExternos.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
            query = query.Where(u =>
                u.Nombres.Contains(filtro) ||
                u.Email.Contains(filtro) ||
                u.Identificacion.Contains(filtro));

        return await query.CountAsync(ct);
    }
}
