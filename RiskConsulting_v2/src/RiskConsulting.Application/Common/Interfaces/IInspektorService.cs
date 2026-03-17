using RiskConsulting.Application.Common.Models;

namespace RiskConsulting.Application.Common.Interfaces;

public interface IInspektorService
{
    Task<InspektorResultadoDto> ConsultarPersonaAsync(
        string            documento,
        string            tipoDocumento,
        CancellationToken ct = default);

    Task<byte[]> ObtenerReporteAsync(
        string            documento,
        CancellationToken ct = default);
}
