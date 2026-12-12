using FluentValidation;
using Mantenimiento.Application.Common.Pagination;
using Mantenimiento.Application.RequestMethods.DTOs;

namespace Mantenimiento.Application.RequestMethods.Validators;

public class GetRequestMethodsQueryValidator : AbstractValidator<GetRequestMethodsQuery>
{
    public GetRequestMethodsQueryValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(10).WithMessage("El nombre no puede exceder los 10 caracteres.");

        this.AddPaginationRules(x => x.PageNumber, x => x.PageSize);
    }
}
