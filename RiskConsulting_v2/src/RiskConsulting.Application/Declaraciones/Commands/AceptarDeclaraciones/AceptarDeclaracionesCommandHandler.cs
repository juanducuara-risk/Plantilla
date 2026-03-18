using MediatR;
using RiskConsulting.Domain.Entities.Declaraciones;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Declaraciones.Commands.AceptarDeclaraciones;

public sealed class AceptarDeclaracionesCommandHandler : IRequestHandler<AceptarDeclaracionesCommand>
{
    private readonly IFormularioRepository  _formularioRepository;
    private readonly IDeclaracionRepository _declaracionRepository;

    public AceptarDeclaracionesCommandHandler(
        IFormularioRepository  formularioRepository,
        IDeclaracionRepository declaracionRepository)
    {
        _formularioRepository  = formularioRepository;
        _declaracionRepository = declaracionRepository;
    }

    public async Task Handle(AceptarDeclaracionesCommand request, CancellationToken cancellationToken)
    {
        var formulario = await _formularioRepository
            .GetByIdAsync(request.IdFormulario, cancellationToken)
            ?? throw new FormularioNotFoundException(request.IdFormulario);

        if (formulario.IdUsuarioCreador != request.IdUsuario)
            throw new AccesoNoAutorizadoException(
                "Solo el propietario del formulario puede aceptar declaraciones.");

        // Obtener declaraciones ya aceptadas para evitar duplicados
        var yaAceptadas = await _declaracionRepository
            .GetByFormularioAsync(request.IdFormulario, cancellationToken);

        var idsYaAceptados = yaAceptadas
            .Where(d => d.Aceptada)
            .Select(d => d.IdTipoDeclaracion)
            .ToHashSet();

        var fechaAceptacion = DateTime.UtcNow;

        foreach (var idDeclaracion in request.IdsDeclaraciones.Distinct())
        {
            if (idsYaAceptados.Contains(idDeclaracion))
                continue;

            await _declaracionRepository.AddDeclaracionFormularioAsync(
                new DeclaracionFormulario
                {
                    IdFormulario      = request.IdFormulario,
                    IdTipoDeclaracion = idDeclaracion,
                    Aceptada          = true,
                    FechaAceptacion   = fechaAceptacion
                },
                cancellationToken);
        }
    }
}
