using Microsoft.EntityFrameworkCore;
using RiskConsulting.Domain.Entities.Usuarios;
using RiskConsulting.Domain.Interfaces;
using RiskConsulting.Infrastructure.Persistence;

namespace RiskConsulting.Infrastructure.Persistence.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly ApplicationDbContext _context;

    public RefreshTokenRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct)
    {
        return await _context.RefreshTokens
            .FirstOrDefaultAsync(x =>
                x.Token == token &&
                !x.Revocado &&
                x.Expira > DateTime.UtcNow, ct);
    }

    public async Task AddAsync(RefreshToken refreshToken, CancellationToken ct)
    {
        _context.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync(ct);
    }

    public async Task RevokeAsync(string token, CancellationToken ct)
    {
        var refreshToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(x => x.Token == token, ct);

        if (refreshToken is null)
            return;

        refreshToken.Revocado = true;
        await _context.SaveChangesAsync(ct);
    }

    public async Task RevokeAllByUsuarioAsync(int idUsuario, CancellationToken ct)
    {
        var tokens = await _context.RefreshTokens
            .Where(x =>
                (x.IdUsuario == idUsuario || x.IdUsuarioExterno == idUsuario) &&
                !x.Revocado)
            .ToListAsync(ct);

        foreach (var token in tokens)
            token.Revocado = true;

        await _context.SaveChangesAsync(ct);
    }
}
