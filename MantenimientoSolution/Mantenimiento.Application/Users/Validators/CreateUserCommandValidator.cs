using FluentValidation;
using Mantenimiento.Application.Users.DTOs;

namespace Mantenimiento.Application.Users.Validators;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre de usuario es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre de usuario no puede exceder los 100 caracteres.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("El apellido de usuario es obligatorio.")
            .MaximumLength(100).WithMessage("El apellido de usuario no puede exceder los 100 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
            .EmailAddress().WithMessage("El correo electrónico no es válido.");

        RuleFor(x => x.Phone)
            .MaximumLength(20).WithMessage("El número de teléfono no puede exceder los 20 caracteres.")
            .Matches(@"^\+?\d{10,15}$").WithMessage("El número de teléfono no es válido.");

        // Es obligatoria, debe tener al menos 8 caracteres, al menos una letra mayúscula, una letra minúscula, un número y un carácter especial    
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria.")
            .MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres.")
            .Matches(@"[A-Z]").WithMessage("La contraseña debe contener al menos una letra mayúscula.")
            .Matches(@"[a-z]").WithMessage("La contraseña debe contener al menos una letra minúscula.")
            .Matches(@"\d").WithMessage("La contraseña debe contener al menos un número.")
            .Matches(@"[\W_]").WithMessage("La contraseña debe contener al menos un carácter especial.");

        RuleFor(x => x.Active)
            .NotNull().WithMessage("El estado de activación es obligatorio.");

        RuleFor(u => u.ProfileId)
            .NotEmpty().WithMessage("El perfil es obligatorio.")
            .GreaterThan(0).WithMessage("El perfil es obligatorio.");
    }
}