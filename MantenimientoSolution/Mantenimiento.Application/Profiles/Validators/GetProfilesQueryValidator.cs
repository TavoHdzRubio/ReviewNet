using FluentValidation;
using Mantenimiento.Application.Profiles.DTOs;

namespace Mantenimiento.Application.Profiles.Validators;

public class GetProfilesQueryValidator : AbstractValidator<GetProfilesQuery>
{
    public GetProfilesQueryValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(100)
            .WithMessage("Name must not exceed 100 characters.");

        RuleFor(x => x.Page)
            .GreaterThan(0)
            .When(x => x.Page.HasValue)
            .WithMessage("Page must be greater than 0.");

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .When(x => x.PageSize.HasValue)
            .WithMessage("PageSize must be greater than 0.");
    }
}