using FluentValidation;

namespace RiskConsulting.Application.Contrapartes.Commands.EditarContraparte;

public class EditarContraparteCommandValidator : AbstractValidator<EditarContraparteCommand>
{
    public EditarContraparteCommandValidator()
    {
        RuleFor(x => x.IdRegister).GreaterThan(0);

        RuleFor(x => x.Nombres)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Apellidos)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(200);
    }
}
