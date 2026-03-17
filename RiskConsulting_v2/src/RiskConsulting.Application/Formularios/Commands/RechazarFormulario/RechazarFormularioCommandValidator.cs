using FluentValidation;

namespace RiskConsulting.Application.Formularios.Commands.RechazarFormulario;

public sealed class RechazarFormularioCommandValidator : AbstractValidator<RechazarFormularioCommand>
{
    public RechazarFormularioCommandValidator()
    {
        RuleFor(x => x.MotivoRechazo)
            .NotEmpty().WithMessage("El motivo de rechazo es requerido.")
            .MinimumLength(20).WithMessage("El motivo de rechazo debe tener al menos 20 caracteres.");
    }
}
