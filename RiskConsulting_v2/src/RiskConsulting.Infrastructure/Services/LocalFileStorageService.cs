using Microsoft.Extensions.Configuration;
using RiskConsulting.Application.Common.Interfaces;

namespace RiskConsulting.Infrastructure.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _basePath;

    public LocalFileStorageService(IConfiguration configuration)
    {
        _basePath = configuration["Storage:BasePath"]
            ?? Path.Combine(Directory.GetCurrentDirectory(), "storage");
    }

    public async Task<string> GuardarArchivoAsync(
        Stream            contenido,
        string            nombreArchivo,
        string            contentType,
        CancellationToken ct = default)
    {
        // Extraer idFormulario del nombreArchivo si viene en formato "idFormulario/nombre"
        // La ruta se organiza como: formularios/{idFormulario}/{timestamp}_{nombreArchivo}
        var timestamp    = DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
        var nombreSeguro = Path.GetFileName(nombreArchivo); // evita path traversal
        var rutaRelativa = Path.Combine("formularios", timestamp + "_" + nombreSeguro)
                               .Replace('\\', '/');

        var rutaAbsoluta = Path.Combine(_basePath, rutaRelativa);
        Directory.CreateDirectory(Path.GetDirectoryName(rutaAbsoluta)!);

        await using var fs = new FileStream(rutaAbsoluta, FileMode.Create, FileAccess.Write);
        await contenido.CopyToAsync(fs, ct);

        return rutaRelativa;
    }

    public Task<Stream> ObtenerArchivoAsync(string ruta, CancellationToken ct = default)
    {
        var rutaAbsoluta = Path.GetFullPath(Path.Combine(_basePath, ruta));

        // Prevenir path traversal: la ruta resuelta debe estar dentro de _basePath
        if (!rutaAbsoluta.StartsWith(Path.GetFullPath(_basePath), StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Ruta de archivo no permitida.");

        if (!File.Exists(rutaAbsoluta))
            throw new FileNotFoundException("Archivo no encontrado.", ruta);

        Stream stream = new FileStream(rutaAbsoluta, FileMode.Open, FileAccess.Read,
            FileShare.Read, bufferSize: 4096, useAsync: true);

        return Task.FromResult(stream);
    }

    public Task EliminarArchivoAsync(string ruta, CancellationToken ct = default)
    {
        var rutaAbsoluta = Path.GetFullPath(Path.Combine(_basePath, ruta));

        if (!rutaAbsoluta.StartsWith(Path.GetFullPath(_basePath), StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Ruta de archivo no permitida.");

        if (File.Exists(rutaAbsoluta))
            File.Delete(rutaAbsoluta);

        return Task.CompletedTask;
    }
}
