using FluentValidation;
using Mantenimiento.Application.Permissions.DTOs;

namespace Mantenimiento.Application.Permissions.Validators;

public class UpdatePermissionCommandValidator : AbstractValidator<UpdatePermissionCommand>
{
    public UpdatePermissionCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El Id del permiso debe ser mayor que cero.");

        this.AddPermissionFieldRules(
            x => x.Name, x => x.Description, x => x.Route, x => x.MethodId, x => x.Key, x => x.ModuleId);

        RuleFor(x => x.Active)
            .NotNull().WithMessage("El estado de activación es obligatorio.");
    }
}
