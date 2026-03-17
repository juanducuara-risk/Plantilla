using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RiskConsulting.Application.Common.Interfaces;
using RiskConsulting.Domain.Exceptions;

namespace RiskConsulting.Infrastructure.Services;

public class BizagiRestService : IBizagiService
{
    private readonly HttpClient                      _http;
    private readonly ILogger<BizagiRestService>      _logger;
    private readonly string                          _usuario;
    private readonly string                          _password;

    public BizagiRestService(
        IHttpClientFactory              factory,
        IConfiguration                  configuration,
        ILogger<BizagiRestService>      logger)
    {
        _http     = factory.CreateClient("Bizagi");
        _logger   = logger;
        _usuario  = configuration["Bizagi:Usuario"]  ?? string.Empty;
        _password = configuration["Bizagi:Password"] ?? string.Empty;
    }

    public Task IniciarFlujoAprobacionAsync(int idFormulario, string tipoFormulario, CancellationToken ct = default)
    {
        var payload = new { idFormulario, tipoFormulario };
        return EjecutarAsync("POST", "process/start", payload, "IniciarFlujoAprobacion", ct);
    }

    public Task NotificarAprobacionAsync(int idFormulario, CancellationToken ct = default)
    {
        var payload = new { idFormulario, estado = "APROBADO" };
        return EjecutarAsync("POST", "process/notify", payload, "NotificarAprobacion", ct);
    }

    public Task NotificarRechazoAsync(int idFormulario, string motivo, CancellationToken ct = default)
    {
        var payload = new { idFormulario, estado = "RECHAZADO", motivo };
        return EjecutarAsync("POST", "process/notify", payload, "NotificarRechazo", ct);
    }

    // ── Núcleo ────────────────────────────────────────────────────────────────

    private async Task EjecutarAsync(
        string            metodo,
        string            endpoint,
        object            payload,
        string            operacion,
        CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            var request = new HttpRequestMessage(new HttpMethod(metodo), endpoint);
            AgregarBasicAuth(request);
            request.Content = System.Net.Http.Json.JsonContent.Create(payload);

            var response = await _http.SendAsync(request, ct);
            sw.Stop();

            _logger.LogInformation(
                "Bizagi [{Operacion}] — HTTP {StatusCode} en {ElapsedMs}ms",
                operacion, (int)response.StatusCode, sw.ElapsedMilliseconds);

            if (!response.IsSuccessStatusCode)
                throw new ExternalServiceException(
                    "BIZAGI_UNAVAILABLE",
                    $"Bizagi respondió con HTTP {(int)response.StatusCode} en [{operacion}].");
        }
        catch (ExternalServiceException)
        {
            throw;
        }
        catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
        {
            sw.Stop();
            _logger.LogWarning(ex,
                "Bizagi [{Operacion}] timeout ({ElapsedMs}ms)",
                operacion, sw.ElapsedMilliseconds);

            throw new ExternalServiceException(
                "BIZAGI_UNAVAILABLE",
                "El BPM Bizagi no respondió.", ex);
        }
        catch (HttpRequestException ex)
        {
            sw.Stop();
            _logger.LogWarning(ex,
                "Bizagi [{Operacion}] error de red ({ElapsedMs}ms)",
                operacion, sw.ElapsedMilliseconds);

            throw new ExternalServiceException(
                "BIZAGI_UNAVAILABLE",
                "El BPM Bizagi no respondió.", ex);
        }
    }

    private void AgregarBasicAuth(HttpRequestMessage request)
    {
        var credenciales = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{_usuario}:{_password}"));
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Basic", credenciales);
    }
}
