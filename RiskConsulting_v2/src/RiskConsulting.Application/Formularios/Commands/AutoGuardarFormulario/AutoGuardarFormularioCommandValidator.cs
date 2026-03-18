using FluentValidation;

namespace RiskConsulting.Application.Formularios.Commands.AutoGuardarFormulario;

public class AutoGuardarFormularioCommandValidator : AbstractValidator<AutoGuardarFormularioCommand>
{
    public AutoGuardarFormularioCommandValidator()
    {
        RuleFor(x => x.IdFormulario).GreaterThan(0);
        RuleFor(x => x.IdUsuario).GreaterThan(0);

        When(x => x.PrimerNombre is not null, () =>
            RuleFor(x => x.PrimerNombre).MaximumLength(100));

        When(x => x.PrimerApellido is not null, () =>
            RuleFor(x => x.PrimerApellido).MaximumLength(100));

        When(x => x.EmailPersona is not null, () =>
            RuleFor(x => x.EmailPersona).EmailAddress().MaximumLength(200));

        When(x => x.EmailJuridica is not null, () =>
            RuleFor(x => x.EmailJuridica).EmailAddress().MaximumLength(200));

        When(x => x.RazonSocial is not null, () =>
            RuleFor(x => x.RazonSocial).MaximumLength(300));
    }
}
