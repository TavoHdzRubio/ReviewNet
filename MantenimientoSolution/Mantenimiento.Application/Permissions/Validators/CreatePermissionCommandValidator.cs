using FluentValidation;
using Mantenimiento.Application.Permissions.DTOs;

namespace Mantenimiento.Application.Permissions.Validators;

public class CreatePermissionCommandValidator : AbstractValidator<CreatePermissionCommand>
{
    public CreatePermissionCommandValidator()
    {
        this.AddPermissionFieldRules(
            x => x.Name, x => x.Description, x => x.Route, x => x.MethodId, x => x.Key, x => x.ModuleId);
    }
}
