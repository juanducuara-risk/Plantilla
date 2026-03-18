using FluentValidation;

namespace RiskConsulting.Application.Declaraciones.Commands.CrearDeclaracion;

public class CrearDeclaracionCommandValidator : AbstractValidator<CrearDeclaracionCommand>
{
    public CrearDeclaracionCommandValidator()
    {
        RuleFor(x => x.Titulo).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Descripcion).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.Orden).GreaterThan(0);
    }
}
