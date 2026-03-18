using MediatR;
using RiskConsulting.Application.Declaraciones.Dtos;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Declaraciones.Commands.EditarDeclaracion;

public sealed class EditarDeclaracionCommandHandler
    : IRequestHandler<EditarDeclaracionCommand, TipoDeclaracionDto>
{
    private readonly IDeclaracionRepository _declaracionRepository;

    public EditarDeclaracionCommandHandler(IDeclaracionRepository declaracionRepository)
    {
        _declaracionRepository = declaracionRepository;
    }

    public async Task<TipoDeclaracionDto> Handle(
        EditarDeclaracionCommand request,
        CancellationToken cancellationToken)
    {
        var declaracion = await _declaracionRepository
            .GetByIdAsync(request.IdTipoDeclaracion, cancellationToken)
            ?? throw new NotFoundException("DECLARACION_NOT_FOUND",
                $"No se encontró la declaración con Id {request.IdTipoDeclaracion}.");

        declaracion.Titulo        = request.Titulo;
        declaracion.Descripcion   = request.Descripcion;
        declaracion.EsObligatoria = request.EsObligatoria;
        declaracion.Activa        = request.Activa;
        declaracion.Orden         = request.Orden;

        await _declaracionRepository.UpdateAsync(declaracion, cancellationToken);

        return TipoDeclaracionDto.FromEntity(declaracion);
    }
}
