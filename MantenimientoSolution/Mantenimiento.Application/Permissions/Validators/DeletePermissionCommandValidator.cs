using FluentValidation;
using Mantenimiento.Application.Permissions.DTOs;

namespace Mantenimiento.Application.Permissions.Validators;

public class DeletePermissionCommandValidator : AbstractValidator<DeletePermissionCommand>
{
    public DeletePermissionCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El Id del permiso debe ser mayor que cero.");
    }
}
