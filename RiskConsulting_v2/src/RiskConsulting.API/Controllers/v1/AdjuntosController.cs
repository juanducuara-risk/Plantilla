using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiskConsulting.Application.Common.Interfaces;
using RiskConsulting.Application.Common.Models;

namespace RiskConsulting.API.Controllers.v1;

[Authorize]
[ApiController]
[Route("api/v1/formularios/{idFormulario:int}/adjuntos")]
public class AdjuntosController : ControllerBase
{
    private static readonly HashSet<string> _tiposMimePermitidos = new(StringComparer.OrdinalIgnoreCase)
    {
        "application/pdf",
        "image/jpeg",
        "image/png"
    };

    private static readonly HashSet<string> _extensionesPermitidas = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".jpg", ".jpeg", ".png"
    };

    private const long MaxTamanoBytes = 35L * 1024 * 1024; // 35 MB

    private readonly IFileStorageService _storage;

    public AdjuntosController(IFileStorageService storage)
    {
        _storage = storage;
    }

    /// <summary>Sube un adjunto (PDF o imagen) para el formulario indicado.</summary>
    [HttpPost]
    [RequestSizeLimit(35 * 1024 * 1024)]
    public async Task<IActionResult> Subir(
        int         idFormulario,
        IFormFile   archivo,
        CancellationToken ct)
    {
        var extension = Path.GetExtension(archivo.FileName);

        if (!_tiposMimePermitidos.Contains(archivo.ContentType) ||
            !_extensionesPermitidas.Contains(extension))
        {
            return StatusCode(StatusCodes.Status415UnsupportedMediaType,
                ApiResponse.Fail<object>(
                    "ADJUNTO_TIPO_INVALIDO",
                    "El archivo debe ser PDF, JPG o PNG."));
        }

        if (archivo.Length > MaxTamanoBytes)
        {
            return StatusCode(StatusCodes.Status413RequestEntityTooLarge,
                ApiResponse.Fail<object>(
                    "ADJUNTO_MAX_SIZE",
                    "El archivo supera el tamaño máximo permitido de 35 MB."));
        }

        var nombreArchivo = $"{idFormulario}/{archivo.FileName}";

        await using var stream = archivo.OpenReadStream();
        var ruta = await _storage.GuardarArchivoAsync(stream, nombreArchivo, archivo.ContentType, ct);

        return StatusCode(StatusCodes.Status201Created,
            ApiResponse.Ok(new { Ruta = ruta }));
    }

    /// <summary>Descarga un adjunto del formulario.</summary>
    [HttpGet("{nombreArchivo}")]
    public async Task<IActionResult> Descargar(
        int    idFormulario,
        string nombreArchivo,
        CancellationToken ct)
    {
        var extension  = Path.GetExtension(nombreArchivo);
        var contentType = extension.ToLowerInvariant() switch
        {
            ".pdf"  => "application/pdf",
            ".jpg"  => "image/jpeg",
            ".jpeg" => "image/jpeg",
            ".png"  => "image/png",
            _       => "application/octet-stream"
        };

        // La key almacenada sigue el patrón: formularios/{timestamp}_{idFormulario}/{nombre}
        // Se busca por nombre de archivo dentro de la carpeta del formulario
        var ruta   = $"formularios/{nombreArchivo}";
        var stream = await _storage.ObtenerArchivoAsync(ruta, ct);

        return File(stream, contentType, nombreArchivo);
    }
}
