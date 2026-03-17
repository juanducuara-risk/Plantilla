using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RiskConsulting.Application.Common.Interfaces;
using RiskConsulting.Application.Common.Models;
using RiskConsulting.Domain.Exceptions;

namespace RiskConsulting.Infrastructure.Services;

public class InspektorHttpService : IInspektorService
{
    private readonly HttpClient                          _http;
    private readonly ILogger<InspektorHttpService>       _logger;
    private readonly string                              _apiKey;
    private readonly string                              _urlConsulta;
    private readonly string                              _urlReporte;

    public InspektorHttpService(
        IHttpClientFactory                    factory,
        IConfiguration                        configuration,
        ILogger<InspektorHttpService>         logger)
    {
        _http        = factory.CreateClient("Inspektor");
        _logger      = logger;
        _apiKey      = configuration["Inspektor:ApiKey"]      ?? string.Empty;
        _urlConsulta = configuration["Inspektor:UrlConsulta"] ?? "consulta";
        _urlReporte  = configuration["Inspektor:UrlReporte"]  ?? "reporte";
    }

    public async Task<InspektorResultadoDto> ConsultarPersonaAsync(
        string            documento,
        string            tipoDocumento,
        CancellationToken ct = default)
    {
        var payload = new { documento, tipoDocumento };

        var response = await EjecutarConRetryAsync(
            () => PostJsonAsync(_urlConsulta, payload, ct),
            operacion: "ConsultarPersona",
            ct);

        var resultado = await response.Content.ReadFromJsonAsync<InspektorApiResponse>(
            cancellationToken: ct);

        return MapearResultado(documento, resultado);
    }

    public async Task<byte[]> ObtenerReporteAsync(
        string            documento,
        CancellationToken ct = default)
    {
        var payload = new { documento };

        var response = await EjecutarConRetryAsync(
            () => PostJsonAsync(_urlReporte, payload, ct),
            operacion: "ObtenerReporte",
            ct);

        return await response.Content.ReadAsByteArrayAsync(ct);
    }

    // ── Retry (1 reintento ante timeout o 5xx) ────────────────────────────────

    private async Task<HttpResponseMessage> EjecutarConRetryAsync(
        Func<Task<HttpResponseMessage>> accion,
        string            operacion,
        CancellationToken ct)
    {
        for (int intento = 1; intento <= 2; intento++)
        {
            var sw = Stopwatch.StartNew();
            try
            {
                var response = await accion();
                sw.Stop();

                _logger.LogInformation(
                    "Inspektor [{Operacion}] intento {Intento} — HTTP {StatusCode} en {ElapsedMs}ms",
                    operacion, intento, (int)response.StatusCode, sw.ElapsedMilliseconds);

                if (response.IsSuccessStatusCode)
                    return response;

                // 5xx → reintentar
                if ((int)response.StatusCode >= 500 && intento < 2)
                {
                    _logger.LogWarning(
                        "Inspektor [{Operacion}] HTTP {StatusCode} — reintentando...",
                        operacion, (int)response.StatusCode);
                    continue;
                }

                throw new ExternalServiceException(
                    "INSPEKTOR_UNAVAILABLE",
                    $"La API de Inspektor respondió con HTTP {(int)response.StatusCode}.");
            }
            catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
            {
                sw.Stop();
                _logger.LogWarning(ex,
                    "Inspektor [{Operacion}] timeout en intento {Intento} ({ElapsedMs}ms)",
                    operacion, intento, sw.ElapsedMilliseconds);

                if (intento < 2) continue;

                throw new ExternalServiceException(
                    "INSPEKTOR_UNAVAILABLE",
                    "La API de Inspektor no respondió.", ex);
            }
            catch (HttpRequestException ex) when (intento < 2)
            {
                sw.Stop();
                _logger.LogWarning(ex,
                    "Inspektor [{Operacion}] error de red en intento {Intento} — reintentando...",
                    operacion, intento);
            }
        }

        // No debería llegar aquí, pero el compilador lo requiere
        throw new ExternalServiceException(
            "INSPEKTOR_UNAVAILABLE",
            "La API de Inspektor no respondió.");
    }

    private Task<HttpResponseMessage> PostJsonAsync(string url, object payload, CancellationToken ct)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.Add("X-Api-Key", _apiKey);
        request.Content = JsonContent.Create(payload);
        return _http.SendAsync(request, ct);
    }

    // ── Mapeo de respuesta ────────────────────────────────────────────────────

    private static InspektorResultadoDto MapearResultado(
        string               documento,
        InspektorApiResponse? resp)
    {
        if (resp is null)
            return new InspektorResultadoDto
            {
                Documento       = documento,
                FechaConsulta   = DateTime.UtcNow
            };

        return new InspektorResultadoDto
        {
            Documento         = documento,
            NombreCompleto    = resp.NombreCompleto ?? string.Empty,
            ApareceEnListas   = resp.Listas?.Count > 0,
            ListasEncontradas = resp.Listas ?? [],
            FechaConsulta     = DateTime.UtcNow
        };
    }

    // ── DTO interno para deserializar la respuesta de la API ─────────────────

    private sealed class InspektorApiResponse
    {
        public string?       NombreCompleto { get; init; }
        public List<string>? Listas         { get; init; }
    }
}
