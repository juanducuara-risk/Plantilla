using MediatR;
using RiskConsulting.Application.Formularios.Dtos;

namespace RiskConsulting.Application.Formularios.Commands.EnviarARevision;

public record EnviarARevisionCommand(
    int IdFormulario,
    int IdUsuario) : IRequest<FormularioSummaryDto>;
