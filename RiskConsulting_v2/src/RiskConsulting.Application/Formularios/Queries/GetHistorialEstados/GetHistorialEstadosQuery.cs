using MediatR;
using RiskConsulting.Application.Formularios.Dtos;

namespace RiskConsulting.Application.Formularios.Queries.GetHistorialEstados;

public record GetHistorialEstadosQuery(
    int IdFormulario,
    int IdUsuarioSolicitante,
    int IdRol
) : IRequest<List<HistorialEstadoDto>>;
