using RiskConsulting.Domain.Entities.Usuarios;

namespace RiskConsulting.Domain.Interfaces;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct);
    Task AddAsync(RefreshToken refreshToken, CancellationToken ct);
    Task RevokeAsync(string token, CancellationToken ct);
    Task RevokeAllByUsuarioAsync(int idUsuario, CancellationToken ct);
}
