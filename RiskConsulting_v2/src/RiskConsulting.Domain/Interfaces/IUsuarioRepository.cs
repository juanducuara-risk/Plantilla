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
    Task<UsuarioExterno> AddUsuarioExternoAsync(UsuarioExterno usuarioExterno, CancellationToken ct);
    Task UpdateUsuarioExternoAsync(UsuarioExterno usuarioExterno, CancellationToken ct);
    Task<bool> ExisteEmailExternoAsync(string email, CancellationToken ct);
    Task<UsuarioExterno?> GetExternoByIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<UsuarioExterno>> GetExternosPaginadosAsync(int page, int pageSize, string? filtro, CancellationToken ct);
    Task<int> GetExternosTotalCountAsync(string? filtro, CancellationToken ct);
}
