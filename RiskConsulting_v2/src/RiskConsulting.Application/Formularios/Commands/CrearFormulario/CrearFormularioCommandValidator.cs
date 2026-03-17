using FluentValidation;

namespace RiskConsulting.Application.Formularios.Commands.CrearFormulario;

public sealed class CrearFormularioCommandValidator : AbstractValidator<CrearFormularioCommand>
{
    public CrearFormularioCommandValidator()
    {
        RuleFor(x => x.IdTipoFormulario)
            .InclusiveBetween(1, 4)
            .WithMessage("El tipo de formulario debe ser un valor entre 1 y 4 (Cliente, Proveedor, Colaboradores, Accionistas).");

        RuleFor(x => x.IdTipoPersona)
            .InclusiveBetween(1, 2)
            .WithMessage("El tipo de persona debe ser 1 (Natural) o 2 (Jurídica).");

        RuleFor(x => x.Documento)
            .NotEmpty().WithMessage("El documento es requerido.")
            .Length(6, 20).WithMessage("El documento debe tener entre 6 y 20 caracteres.")
            .Matches(@"^[0-9A-Za-z\-]+$").WithMessage("El documento solo puede contener números, letras y guiones.");

        RuleFor(x => x.IdTipoDocumento)
            .GreaterThan(0).WithMessage("El tipo de documento es requerido.");
    }
}
