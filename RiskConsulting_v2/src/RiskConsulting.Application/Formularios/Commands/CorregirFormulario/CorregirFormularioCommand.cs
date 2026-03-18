using MediatR;
using RiskConsulting.Application.Formularios.Dtos;

namespace RiskConsulting.Application.Formularios.Commands.CorregirFormulario;

public record CorregirFormularioCommand(
    int IdFormulario,
    int IdUsuario
) : IRequest<FormularioSummaryDto>;
