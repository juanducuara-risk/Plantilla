using FluentValidation;

namespace RiskConsulting.Application.Registro.Commands.RegistrarContraparte;

public class RegistrarContraparteCommandValidator : AbstractValidator<RegistrarContraparteCommand>
{
    public RegistrarContraparteCommandValidator()
    {
        RuleFor(x => x.Identificacion)
            .NotEmpty()
            .Length(6, 20)
            .Matches(@"^[0-9A-Za-z\-]+$")
            .WithMessage("La identificación solo puede contener números, letras y guiones.");

        RuleFor(x => x.IdTipoDocumento).GreaterThan(0);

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

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Must(ContenerAlMenosUnNumero)
            .WithMessage("La contraseña debe contener al menos un número.");

        RuleFor(x => x.ConfirmarPassword)
            .Equal(x => x.Password)
            .WithMessage("Las contraseñas no coinciden.");

        RuleFor(x => x.IdTipoFormulario).InclusiveBetween(1, 4);
        RuleFor(x => x.IdTipoPersona).InclusiveBetween(1, 2);
    }

    private static bool ContenerAlMenosUnNumero(string password) =>
        password.Any(char.IsDigit);
}
