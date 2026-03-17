using MediatR;

namespace RiskConsulting.Application.Usuarios.Queries.GetUsuariosPaginados;

public record GetUsuariosPaginadosQuery(
    int Page,
    int PageSize,
    string? Filtro) : IRequest<UsuariosPaginadosResult>;
