using MediatR;
using RiskConsulting.Application.Formularios.Dtos;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Formularios.Queries.GetFormulariosUsuario;

public sealed class GetFormulariosUsuarioQueryHandler
    : IRequestHandler<GetFormulariosUsuarioQuery, List<FormularioSummaryDto>>
{
    private readonly IFormularioRepository _formularioRepository;

    public GetFormulariosUsuarioQueryHandler(IFormularioRepository formularioRepository)
    {
        _formularioRepository = formularioRepository;
    }

    public async Task<List<FormularioSummaryDto>> Handle(
        GetFormulariosUsuarioQuery request,
        CancellationToken cancellationToken)
    {
        var esUsuarioExterno = request.IdRol == (int)RolEnum.UsuarioExterno;

        // Externos solo ven sus propios formularios; internos ven todos
        var idUsuarioFiltro = esUsuarioExterno ? request.IdUsuario : (int?)null;

        var formularios = await _formularioRepository.GetPaginadosAsync(
            idUsuarioFiltro,
            request.IdEstadoFiltro,
            request.Page,
            request.PageSize,
            cancellationToken);

        return formularios
            .Select(FormularioSummaryDto.FromEntity)
            .ToList();
    }
}
