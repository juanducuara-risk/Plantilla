using MediatR;
using RiskConsulting.Application.Usuarios.Dtos;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Usuarios.Queries.GetUsuariosPaginados;

public sealed class GetUsuariosPaginadosQueryHandler
    : IRequestHandler<GetUsuariosPaginadosQuery, UsuariosPaginadosResult>
{
    private readonly IUsuarioRepository _usuarioRepository;

    public GetUsuariosPaginadosQueryHandler(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<UsuariosPaginadosResult> Handle(
        GetUsuariosPaginadosQuery request,
        CancellationToken cancellationToken)
    {
        var items = await _usuarioRepository.GetAllPaginadosAsync(
            request.Page, request.PageSize, request.Filtro, cancellationToken);

        var totalCount = await _usuarioRepository.GetTotalCountAsync(
            request.Filtro, cancellationToken);

        var dtos = items
            .Select(u => new UsuarioSummaryDto(
                IdUsuario:      u.IdUsuario,
                NombreCompleto: u.NombreCompleto,
                Email:          u.Email,
                Usuario:        u.Usuario1,
                Rol:            ((RolEnum)u.IdRol).ToString(),
                Activo:         u.Activo,
                FechaCreacion:  u.FechaCreacion))
            .ToList()
            .AsReadOnly();

        return new UsuariosPaginadosResult(dtos, totalCount, request.Page, request.PageSize);
    }
}
