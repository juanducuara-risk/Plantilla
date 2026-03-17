using MediatR;
using RiskConsulting.Application.Formularios.Dtos;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Formularios.Queries.GetFormularioPorId;

public sealed class GetFormularioPorIdQueryHandler
    : IRequestHandler<GetFormularioPorIdQuery, FormularioDetalleDto>
{
    private readonly IFormularioRepository _formularioRepository;

    public GetFormularioPorIdQueryHandler(IFormularioRepository formularioRepository)
    {
        _formularioRepository = formularioRepository;
    }

    public async Task<FormularioDetalleDto> Handle(
        GetFormularioPorIdQuery request,
        CancellationToken cancellationToken)
    {
        var formulario = await _formularioRepository.GetByIdAsync(request.IdFormulario, cancellationToken)
            ?? throw new FormularioNotFoundException(request.IdFormulario);

        var esUsuarioExterno = request.IdRol == (int)RolEnum.UsuarioExterno;

        if (esUsuarioExterno && formulario.IdUsuarioCreador != request.IdUsuarioSolicitante)
            throw new AccesoNoAutorizadoException(
                "No tiene permiso para ver este formulario.");

        return FormularioDetalleDto.FromEntity(formulario);
    }
}
