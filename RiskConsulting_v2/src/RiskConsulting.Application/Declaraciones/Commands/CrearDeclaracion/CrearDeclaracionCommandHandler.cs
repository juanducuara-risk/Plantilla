using MediatR;
using RiskConsulting.Application.Declaraciones.Dtos;
using RiskConsulting.Domain.Entities.Declaraciones;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Declaraciones.Commands.CrearDeclaracion;

public sealed class CrearDeclaracionCommandHandler
    : IRequestHandler<CrearDeclaracionCommand, TipoDeclaracionDto>
{
    private readonly IDeclaracionRepository _declaracionRepository;

    public CrearDeclaracionCommandHandler(IDeclaracionRepository declaracionRepository)
    {
        _declaracionRepository = declaracionRepository;
    }

    public async Task<TipoDeclaracionDto> Handle(
        CrearDeclaracionCommand request,
        CancellationToken cancellationToken)
    {
        var declaracion = new TipoDeclaracion
        {
            Titulo        = request.Titulo,
            Descripcion   = request.Descripcion,
            EsObligatoria = request.EsObligatoria,
            Activa        = true,
            Orden         = request.Orden
        };

        await _declaracionRepository.AddAsync(declaracion, cancellationToken);

        return TipoDeclaracionDto.FromEntity(declaracion);
    }
}
