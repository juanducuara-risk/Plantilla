using RiskConsulting.Domain.Entities.Formularios;

namespace RiskConsulting.Domain.Interfaces;

public interface IFormularioRepository
{
    Task<FormularioDatosBasicos?> GetByIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<FormularioDatosBasicos>> GetByUsuarioAsync(int idUsuario, CancellationToken ct);
    Task<IReadOnlyList<FormularioDatosBasicos>> GetPendientesPorEstadoAsync(int idEstado, CancellationToken ct);
    Task<IReadOnlyList<FormularioDatosBasicos>> GetPaginadosAsync(
        int? idUsuario, int? idEstado, int page, int pageSize, CancellationToken ct);
    Task<bool> ExisteDocumentoActivoAsync(string documento, int idTipoFormulario, CancellationToken ct);
    Task<FormularioDatosBasicos> AddAsync(FormularioDatosBasicos formulario, CancellationToken ct);
    Task UpdateAsync(FormularioDatosBasicos formulario, CancellationToken ct);
}
