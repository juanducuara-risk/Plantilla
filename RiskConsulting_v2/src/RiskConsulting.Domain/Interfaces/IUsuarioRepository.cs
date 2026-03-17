using RiskConsulting.Domain.Entities.Usuarios;

namespace RiskConsulting.Domain.Interfaces;

public interface IUsuarioRepository
{
    Task<Usuario?> GetByUsuarioNameAsync(string username, CancellationToken ct);
    Task<UsuarioExterno?> GetByIdentificacionAsync(string identificacion, CancellationToken ct);
    Task<Usuario?> GetByIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Usuario>> GetAllPaginadosAsync(int page, int pageSize, string? filtro, CancellationToken ct);
    Task<int> GetTotalCountAsync(string? filtro, CancellationToken ct);
    Task<bool> ExisteEmailAsync(string email, CancellationToken ct);
    Task<bool> ExisteUsernameAsync(string username, CancellationToken ct);
    Task<Usuario> AddAsync(Usuario usuario, CancellationToken ct);
    Task UpdateAsync(Usuario usuario, CancellationToken ct);
}
