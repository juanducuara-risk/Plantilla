using MediatR;
using RiskConsulting.Domain.Exceptions;
using RiskConsulting.Domain.Interfaces;

namespace RiskConsulting.Application.Contrapartes.Commands.ResetearPasswordContraparte;

public sealed class ResetearPasswordContraparteCommandHandler
    : IRequestHandler<ResetearPasswordContraparteCommand>
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher    _passwordHasher;

    public ResetearPasswordContraparteCommandHandler(
        IUsuarioRepository usuarioRepository,
        IPasswordHasher    passwordHasher)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher    = passwordHasher;
    }

    public async Task Handle(
        ResetearPasswordContraparteCommand request,
        CancellationToken cancellationToken)
    {
        var contraparte = await _usuarioRepository
            .GetExternoByIdAsync(request.IdRegister, cancellationToken)
            ?? throw new NotFoundException("CONTRAPARTE_NOT_FOUND",
                $"No se encontró la contraparte con Id {request.IdRegister}.");

        contraparte.PasswordHash = _passwordHasher.Hashear(request.NuevoPassword);

        await _usuarioRepository.UpdateUsuarioExternoAsync(contraparte, cancellationToken);
    }
}
