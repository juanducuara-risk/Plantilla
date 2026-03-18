using MediatR;
using RiskConsulting.Application.Contrapartes.Dtos;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Contrapartes.Commands.EditarContraparte;

public sealed class EditarContraparteCommandHandler
    : IRequestHandler<EditarContraparteCommand, ContraparteDto>
{
    private readonly IUsuarioRepository _usuarioRepository;

    public EditarContraparteCommandHandler(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<ContraparteDto> Handle(
        EditarContraparteCommand request,
        CancellationToken cancellationToken)
    {
        var contraparte = await _usuarioRepository
            .GetExternoByIdAsync(request.IdRegister, cancellationToken)
            ?? throw new NotFoundException("CONTRAPARTE_NOT_FOUND",
                $"No se encontró la contraparte con Id {request.IdRegister}.");

        // Verificar que el nuevo email no esté en uso por otra contraparte
        if (!string.Equals(contraparte.Email, request.Email, StringComparison.OrdinalIgnoreCase))
        {
            var emailEnUso = await _usuarioRepository
                .ExisteEmailExternoAsync(request.Email, cancellationToken);

            if (emailEnUso)
                throw new InvalidOperationException(
                    $"El correo '{request.Email}' ya está registrado por otra contraparte.");
        }

        contraparte.Nombres   = request.Nombres;
        contraparte.Apellidos = request.Apellidos;
        contraparte.Email     = request.Email;

        await _usuarioRepository.UpdateUsuarioExternoAsync(contraparte, cancellationToken);

        return ContraparteDto.FromEntity(contraparte);
    }
}
