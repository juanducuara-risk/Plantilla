using RiskConsulting.Domain.Entities.Usuarios;

namespace RiskConsulting.Domain.Interfaces;

public interface IUsuarioRepository
{
    Task<Usuario?> GetByUsuarioNameAsync(string username, CancellationToken ct);
    Task<UsuarioExterno?> GetByIdentificacionAsync(string identificacion, CancellationToken ct);
    Task<IReadOnlyList<Usuario>> GetAllPaginadosAsync(int page, int pageSize, CancellationToken ct);
    Task<int> GetTotalCountAsync(CancellationToken ct);
    Task<Usuario> AddAsync(Usuario usuario, CancellationToken ct);
    Task UpdateAsync(Usuario usuario, CancellationToken ct);
}
