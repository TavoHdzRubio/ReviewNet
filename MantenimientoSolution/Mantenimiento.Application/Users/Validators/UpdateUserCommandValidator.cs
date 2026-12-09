using FluentValidation;
using Mantenimiento.Application.Users.DTOs;

namespace Mantenimiento.Application.Users.Validators;

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El Id del usuario debe ser mayor que cero.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del usuario no puede estar vacío.")
            .MaximumLength(100).WithMessage("El nombre del usuario no puede tener más de 100 caracteres.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("El apellido del usuario no puede estar vacío.")
            .MaximumLength(100).WithMessage("El apellido del usuario no puede tener más de 100 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo electrónico del usuario no puede estar vacío.")
            .EmailAddress().WithMessage("El correo electrónico del usuario no es válido.");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("El teléfono del usuario no puede estar vacío.")
            .Matches(@"^\+?\d{10,15}$").WithMessage("El teléfono del usuario no es válido.");
        
        RuleFor(u => u.ProfileId)
            .NotEmpty().WithMessage("El perfil es obligatorio.")
            .GreaterThan(0).WithMessage("El perfil es obligatorio.");
    }
}