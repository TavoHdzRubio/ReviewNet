using FluentValidation;
using Mantenimiento.Application.Common.Pagination;
using Mantenimiento.Application.Profiles.DTOs;

namespace Mantenimiento.Application.Profiles.Validators;

public class GetProfilesQueryValidator : AbstractValidator<GetProfilesQuery>
{
    public GetProfilesQueryValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(100)
            .WithMessage("Name must not exceed 100 characters.");

        this.AddPaginationRules(x => x.PageNumber, x => x.PageSize);
    }
}