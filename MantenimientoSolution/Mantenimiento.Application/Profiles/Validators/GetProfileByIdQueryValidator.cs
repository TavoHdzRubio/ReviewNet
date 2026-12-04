using FluentValidation;
using Mantenimiento.Application.Profiles.DTOs;

namespace Mantenimiento.Application.Profiles.Validators;

public class GetProfileByIdQueryValidator  : AbstractValidator<GetProfileByIdQuery>
{
    public GetProfileByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El Id del perfil debe ser mayor que cero.");
    }
}