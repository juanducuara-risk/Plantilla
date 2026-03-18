using FluentValidation;

namespace RiskConsulting.Application.Declaraciones.Commands.AceptarDeclaraciones;

public class AceptarDeclaracionesCommandValidator : AbstractValidator<AceptarDeclaracionesCommand>
{
    public AceptarDeclaracionesCommandValidator()
    {
        RuleFor(x => x.IdFormulario).GreaterThan(0);
        RuleFor(x => x.IdUsuario).GreaterThan(0);
        RuleFor(x => x.IdsDeclaraciones).NotEmpty();
    }
}
