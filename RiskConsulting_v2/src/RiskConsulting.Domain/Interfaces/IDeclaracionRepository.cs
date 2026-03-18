using RiskConsulting.Domain.Entities.Declaraciones;

namespace RiskConsulting.Domain.Interfaces;

public interface IDeclaracionRepository
{
    Task<IReadOnlyList<TipoDeclaracion>> GetActivasAsync(CancellationToken ct);
    Task<TipoDeclaracion?> GetByIdAsync(int id, CancellationToken ct);
    Task<TipoDeclaracion> AddAsync(TipoDeclaracion declaracion, CancellationToken ct);
    Task UpdateAsync(TipoDeclaracion declaracion, CancellationToken ct);
    Task AddDeclaracionFormularioAsync(DeclaracionFormulario declaracion, CancellationToken ct);
    Task<IReadOnlyList<DeclaracionFormulario>> GetByFormularioAsync(int idFormulario, CancellationToken ct);
}
