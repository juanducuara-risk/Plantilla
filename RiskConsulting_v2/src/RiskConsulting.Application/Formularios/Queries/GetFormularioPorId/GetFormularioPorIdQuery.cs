using MediatR;
using RiskConsulting.Application.Formularios.Dtos;

namespace RiskConsulting.Application.Formularios.Queries.GetFormularioPorId;

public record GetFormularioPorIdQuery(
    int IdFormulario,
    int IdUsuarioSolicitante,
    int IdRol) : IRequest<FormularioDetalleDto>;
