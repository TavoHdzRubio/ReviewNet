using FluentValidation;
using Mantenimiento.Application.Common.Pagination;
using Mantenimiento.Application.Modules.DTOs;

namespace Mantenimiento.Application.Modules.Validators;

public class GetModulesQueryValidator : AbstractValidator<GetModulesQuery>
{
    public GetModulesQueryValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(100).WithMessage("El nombre no puede exceder los 100 caracteres.");

        this.AddPaginationRules(x => x.PageNumber, x => x.PageSize);
    }
}
