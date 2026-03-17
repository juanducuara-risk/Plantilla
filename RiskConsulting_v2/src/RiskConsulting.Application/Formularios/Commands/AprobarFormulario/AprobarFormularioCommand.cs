using MediatR;
using RiskConsulting.Application.Formularios.Dtos;

namespace RiskConsulting.Application.Formularios.Commands.AprobarFormulario;

public record AprobarFormularioCommand(
    int IdFormulario,
    int IdUsuario,
    int IdRol) : IRequest<FormularioSummaryDto>;
