using RiskConsulting.Domain.Entities.Formularios;

namespace RiskConsulting.Domain.Interfaces;

public interface IHistorialFormularioRepository
{
    Task AddAsync(HistorialEstadoFormulario historial, CancellationToken ct);
    Task<IReadOnlyList<HistorialEstadoFormulario>> GetByFormularioAsync(int idFormulario, CancellationToken ct);
}
