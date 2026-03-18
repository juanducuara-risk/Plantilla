using FluentValidation;

namespace RiskConsulting.Application.Contrapartes.Commands.ResetearPasswordContraparte;

public class ResetearPasswordContraparteCommandValidator
    : AbstractValidator<ResetearPasswordContraparteCommand>
{
    public ResetearPasswordContraparteCommandValidator()
    {
        RuleFor(x => x.IdRegister).GreaterThan(0);

        RuleFor(x => x.NuevoPassword)
            .NotEmpty()
            .MinimumLength(8)
            .Must(p => p.Any(char.IsDigit))
            .WithMessage("La contraseña debe contener al menos un número.");
    }
}
