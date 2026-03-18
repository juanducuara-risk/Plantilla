using MediatR;
using RiskConsulting.Application.Registro.Dtos;

namespace RiskConsulting.Application.Registro.Commands.RegistrarContraparte;

public record RegistrarContraparteCommand(
    string Identificacion,
    int    IdTipoDocumento,
    string Nombres,
    string Apellidos,
    string Email,
    string Password,
    string ConfirmarPassword,
    int    IdTipoFormulario,
    int    IdTipoPersona
) : IRequest<RegistroResultDto>;
