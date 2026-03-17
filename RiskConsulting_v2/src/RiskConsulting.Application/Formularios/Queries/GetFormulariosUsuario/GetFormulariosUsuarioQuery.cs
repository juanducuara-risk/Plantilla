using MediatR;
using RiskConsulting.Application.Formularios.Dtos;

namespace RiskConsulting.Application.Formularios.Queries.GetFormulariosUsuario;

public record GetFormulariosUsuarioQuery(
    int IdUsuario,
    int IdRol,
    int? IdEstadoFiltro,
    int Page,
    int PageSize) : IRequest<List<FormularioSummaryDto>>;
