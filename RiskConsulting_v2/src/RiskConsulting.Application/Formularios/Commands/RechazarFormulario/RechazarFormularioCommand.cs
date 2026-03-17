using MediatR;
using RiskConsulting.Application.Formularios.Dtos;

namespace RiskConsulting.Application.Formularios.Commands.RechazarFormulario;

public record RechazarFormularioCommand(
    int IdFormulario,
    int IdUsuario,
    string MotivoRechazo) : IRequest<FormularioSummaryDto>;
