using FluentValidation;
using Mantenimiento.Application.Users.DTOs;

namespace Mantenimiento.Application.Users.Validators;

public class DeleteUserCommandValidator : AbstractValidator<DeleteUserCommand>
{
    public DeleteUserCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El Id del usuario debe ser mayor que cero.");
    }
}