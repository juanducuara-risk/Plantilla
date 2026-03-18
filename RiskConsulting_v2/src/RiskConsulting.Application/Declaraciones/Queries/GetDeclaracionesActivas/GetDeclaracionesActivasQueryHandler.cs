using MediatR;
using RiskConsulting.Application.Declaraciones.Dtos;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Declaraciones.Queries.GetDeclaracionesActivas;

public sealed class GetDeclaracionesActivasQueryHandler
    : IRequestHandler<GetDeclaracionesActivasQuery, List<TipoDeclaracionDto>>
{
    private readonly IDeclaracionRepository _declaracionRepository;

    public GetDeclaracionesActivasQueryHandler(IDeclaracionRepository declaracionRepository)
    {
        _declaracionRepository = declaracionRepository;
    }

    public async Task<List<TipoDeclaracionDto>> Handle(
        GetDeclaracionesActivasQuery request,
        CancellationToken cancellationToken)
    {
        var declaraciones = await _declaracionRepository.GetActivasAsync(cancellationToken);
        return declaraciones.Select(TipoDeclaracionDto.FromEntity).ToList();
    }
}
