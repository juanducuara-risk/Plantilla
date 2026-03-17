namespace RiskConsulting.Application.Common.Interfaces;

public interface IFileStorageService
{
    /// <summary>Guarda el archivo y retorna la ruta relativa (key).</summary>
    Task<string> GuardarArchivoAsync(
        Stream            contenido,
        string            nombreArchivo,
        string            contentType,
        CancellationToken ct = default);

    /// <summary>Abre un stream de lectura para la ruta/key indicada.</summary>
    Task<Stream> ObtenerArchivoAsync(string ruta, CancellationToken ct = default);

    /// <summary>Elimina el archivo asociado a la ruta/key indicada.</summary>
    Task EliminarArchivoAsync(string ruta, CancellationToken ct = default);
}
