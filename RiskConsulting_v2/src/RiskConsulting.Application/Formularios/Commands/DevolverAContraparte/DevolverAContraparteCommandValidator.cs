using FluentValidation;

namespace RiskConsulting.Application.Formularios.Commands.DevolverAContraparte;

public class DevolverAContraparteCommandValidator : AbstractValidator<DevolverAContraparteCommand>
{
    public DevolverAContraparteCommandValidator()
    {
        RuleFor(x => x.IdFormulario).GreaterThan(0);
        RuleFor(x => x.IdUsuario).GreaterThan(0);
        RuleFor(x => x.ObservacionDevolucion)
            .NotEmpty()
            .MinimumLength(20)
            .WithMessage("La observación de devolución debe tener al menos 20 caracteres.")
            .MaximumLength(2000);
    }
}
