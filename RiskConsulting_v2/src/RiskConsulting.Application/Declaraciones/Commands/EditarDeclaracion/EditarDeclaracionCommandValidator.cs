using FluentValidation;

namespace RiskConsulting.Application.Declaraciones.Commands.EditarDeclaracion;

public class EditarDeclaracionCommandValidator : AbstractValidator<EditarDeclaracionCommand>
{
    public EditarDeclaracionCommandValidator()
    {
        RuleFor(x => x.IdTipoDeclaracion).GreaterThan(0);
        RuleFor(x => x.Titulo).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Descripcion).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.Orden).GreaterThan(0);
    }
}
