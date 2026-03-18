using RiskConsulting.Domain.Entities.Formularios;
using RiskConsulting.Domain.Enums;

namespace RiskConsulting.Application.Formularios.Dtos;

public sealed record HistorialEstadoDto(
    int     IdHistorial,
    string  EstadoAnterior,
    string  EstadoNuevo,
    string? NombreUsuario,
    string  FechaCambio,
    string? Observacion)
{
    public static HistorialEstadoDto FromEntity(HistorialEstadoFormulario h) => new(
        h.IdHistorial,
        EstadoLabel(h.EstadoAnterior),
        EstadoLabel(h.EstadoNuevo),
        h.NombreUsuario,
        h.FechaCambio.ToString("yyyy-MM-ddTHH:mm:ssZ"),
        h.Observacion);

    private static string EstadoLabel(int idEstado) =>
        Enum.IsDefined(typeof(EstadoFormularioEnum), idEstado)
            ? ((EstadoFormularioEnum)idEstado).ToString()
            : idEstado.ToString();
}
