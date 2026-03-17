namespace RiskConsulting.Application.Common.Interfaces;

public interface IBizagiService
{
    Task IniciarFlujoAprobacionAsync(int idFormulario, string tipoFormulario, CancellationToken ct = default);
    Task NotificarAprobacionAsync(int idFormulario, CancellationToken ct = default);
    Task NotificarRechazoAsync(int idFormulario, string motivo, CancellationToken ct = default);
}
