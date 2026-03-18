using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RiskConsulting.Application.Common.Interfaces;

namespace RiskConsulting.Infrastructure.Services;

/// <summary>
/// Stub de Bizagi BPM. No activo en Cosméticos Samy.
/// Cuando se requiera, crear BizagiHttpService con la implementación REST real
/// y reemplazar el registro en DependencyInjection sin cambiar IBizagiService.
/// </summary>
public class BizagiRestService : IBizagiService
{
    private readonly ILogger<BizagiRestService> _logger;
    private readonly bool                       _habilitado;

    public BizagiRestService(
        IConfiguration              configuration,
        ILogger<BizagiRestService>  logger)
    {
        _logger     = logger;
        _habilitado = configuration.GetValue<bool>("Bizagi:Habilitado");
    }

    public Task IniciarFlujoAprobacionAsync(int idFormulario, string tipoFormulario, CancellationToken ct = default)
    {
        if (!_habilitado)
        {
            _logger.LogInformation("Bizagi deshabilitado. Acción omitida: {Metodo}", nameof(IniciarFlujoAprobacionAsync));
            return Task.CompletedTask;
        }

        // TODO: implementar cuando Bizagi se active en este cliente
        return Task.CompletedTask;
    }

    public Task NotificarAprobacionAsync(int idFormulario, CancellationToken ct = default)
    {
        if (!_habilitado)
        {
            _logger.LogInformation("Bizagi deshabilitado. Acción omitida: {Metodo}", nameof(NotificarAprobacionAsync));
            return Task.CompletedTask;
        }

        return Task.CompletedTask;
    }

    public Task NotificarRechazoAsync(int idFormulario, string motivo, CancellationToken ct = default)
    {
        if (!_habilitado)
        {
            _logger.LogInformation("Bizagi deshabilitado. Acción omitida: {Metodo}", nameof(NotificarRechazoAsync));
            return Task.CompletedTask;
        }

        return Task.CompletedTask;
    }
}
