namespace RiskConsulting.API.Common;

public sealed class ApiResponse<T>
{
    public bool Exitoso { get; init; }
    public string Mensaje { get; init; } = string.Empty;
    public T? Data { get; init; }
    public IReadOnlyList<string> Errores { get; init; } = [];

    public static ApiResponse<T> Ok(T data, string mensaje = "Operación exitosa.") =>
        new() { Exitoso = true, Mensaje = mensaje, Data = data };

    public static ApiResponse<T> Fallo(string mensaje, IReadOnlyList<string>? errores = null) =>
        new() { Exitoso = false, Mensaje = mensaje, Errores = errores ?? [] };
}
