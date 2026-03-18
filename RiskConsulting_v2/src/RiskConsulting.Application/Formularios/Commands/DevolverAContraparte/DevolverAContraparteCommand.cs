using MediatR;
using RiskConsulting.Application.Formularios.Dtos;

namespace RiskConsulting.Application.Formularios.Commands.DevolverAContraparte;

public record DevolverAContraparteCommand(
    int    IdFormulario,
    int    IdUsuario,
    int    IdRol,
    string ObservacionDevolucion
) : IRequest<FormularioSummaryDto>;
