using FluentValidation;
using Mantenimiento.Application.Common.Pagination;
using Mantenimiento.Application.Permissions.DTOs;

namespace Mantenimiento.Application.Permissions.Validators;

public class GetPermissionsQueryValidator : AbstractValidator<GetPermissionsQuery>
{
    public GetPermissionsQueryValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(100).WithMessage("El nombre no puede exceder los 100 caracteres.");

        RuleFor(x => x.ModuleId)
            .GreaterThan(0).WithMessage("El Id del módulo debe ser mayor que cero.");

        RuleFor(x => x.MethodId)
            .GreaterThan(0).WithMessage("El Id del método debe ser mayor que cero.");

        this.AddPaginationRules(x => x.PageNumber, x => x.PageSize);
    }
}
