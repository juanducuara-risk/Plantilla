using RiskConsulting.Application.Usuarios.Dtos;

namespace RiskConsulting.Application.Usuarios.Queries.GetUsuariosPaginados;

public record UsuariosPaginadosResult(
    IReadOnlyList<UsuarioSummaryDto> Items,
    int TotalCount,
    int Page,
    int PageSize)
{
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;
}
