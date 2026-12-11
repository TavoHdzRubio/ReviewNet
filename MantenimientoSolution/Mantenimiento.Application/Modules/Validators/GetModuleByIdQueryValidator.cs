using FluentValidation;
using Mantenimiento.Application.Modules.DTOs;

namespace Mantenimiento.Application.Modules.Validators;

public class GetModuleByIdQueryValidator : AbstractValidator<GetModuleByIdQuery>
{
    public GetModuleByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El Id del módulo debe ser mayor que cero.");
    }
}
