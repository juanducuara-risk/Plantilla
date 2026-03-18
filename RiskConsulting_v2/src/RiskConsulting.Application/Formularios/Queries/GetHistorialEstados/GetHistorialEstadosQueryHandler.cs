using MediatR;
using RiskConsulting.Application.Formularios.Dtos;
using RiskConsulting.Domain.Enums;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Formularios.Queries.GetHistorialEstados;

public sealed class GetHistorialEstadosQueryHandler
    : IRequestHandler<GetHistorialEstadosQuery, List<HistorialEstadoDto>>
{
    private readonly IFormularioRepository          _formularioRepository;
    private readonly IHistorialFormularioRepository _historialRepository;

    public GetHistorialEstadosQueryHandler(
        IFormularioRepository          formularioRepository,
        IHistorialFormularioRepository historialRepository)
    {
        _formularioRepository = formularioRepository;
        _historialRepository  = historialRepository;
    }

    public async Task<List<HistorialEstadoDto>> Handle(
        GetHistorialEstadosQuery request,
        CancellationToken cancellationToken)
    {
        var formulario = await _formularioRepository.GetByIdAsync(request.IdFormulario, cancellationToken)
            ?? throw new FormularioNotFoundException(request.IdFormulario);

        // UsuarioExterno solo puede ver el historial de sus propios formularios
        if ((RolEnum)request.IdRol == RolEnum.UsuarioExterno &&
            formulario.IdUsuarioCreador != request.IdUsuarioSolicitante)
            throw new AccesoNoAutorizadoException("No tiene permiso para ver el historial de este formulario.");

        var historial = await _historialRepository.GetByFormularioAsync(request.IdFormulario, cancellationToken);

        return historial.Select(HistorialEstadoDto.FromEntity).ToList();
    }
}
