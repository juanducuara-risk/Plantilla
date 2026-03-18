using MediatR;
using RiskConsulting.Application.Contrapartes.Dtos;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Contrapartes.Queries.GetContrapartesPaginadas;

public sealed class GetContrapartesPaginadasQueryHandler
    : IRequestHandler<GetContrapartesPaginadasQuery, ContrapartesPaginadasResult>
{
    private readonly IUsuarioRepository _usuarioRepository;

    public GetContrapartesPaginadasQueryHandler(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<ContrapartesPaginadasResult> Handle(
        GetContrapartesPaginadasQuery request,
        CancellationToken cancellationToken)
    {
        var items = await _usuarioRepository.GetExternosPaginadosAsync(
            request.Page, request.PageSize, request.Filtro, cancellationToken);

        var totalCount = await _usuarioRepository.GetExternosTotalCountAsync(
            request.Filtro, cancellationToken);

        var dtos = items
            .Select(ContraparteDto.FromEntity)
            .ToList()
            .AsReadOnly();

        return new ContrapartesPaginadasResult(dtos, totalCount, request.Page, request.PageSize);
    }
}
