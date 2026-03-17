using FluentValidation;

namespace RiskConsulting.Application.Usuarios.Commands.CrearUsuario;

public sealed class CrearUsuarioCommandValidator : AbstractValidator<CrearUsuarioCommand>
{
    public CrearUsuarioCommandValidator()
    {
        RuleFor(x => x.NombreCompleto)
            .NotEmpty().WithMessage("El nombre completo es requerido.")
            .MaximumLength(200).WithMessage("El nombre completo no puede superar 200 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo electrónico es requerido.")
            .EmailAddress().WithMessage("El correo electrónico no tiene un formato válido.");

        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("El nombre de usuario es requerido.")
            .MaximumLength(100).WithMessage("El nombre de usuario no puede superar 100 caracteres.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es requerida.")
            .MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres.")
            .Must(p => p.Any(char.IsDigit))
                .WithMessage("La contraseña debe contener al menos 1 número.");

        RuleFor(x => x.IdRol)
            .InclusiveBetween(1, 3).WithMessage("El rol debe ser un valor entre 1 y 3.");
    }
}
