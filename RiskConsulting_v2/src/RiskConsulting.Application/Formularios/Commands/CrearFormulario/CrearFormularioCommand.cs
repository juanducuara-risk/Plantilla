using MediatR;
using RiskConsulting.Application.Formularios.Dtos;

namespace RiskConsulting.Application.Formularios.Commands.CrearFormulario;

public record CrearFormularioCommand(
    int IdTipoFormulario,
    int IdTipoPersona,
    string Documento,
    int IdTipoDocumento,
    int IdUsuarioCreador) : IRequest<FormularioSummaryDto>;
