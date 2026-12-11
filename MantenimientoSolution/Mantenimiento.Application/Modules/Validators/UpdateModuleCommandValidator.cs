using FluentValidation;
using Mantenimiento.Application.Modules.DTOs;

namespace Mantenimiento.Application.Modules.Validators;

public class UpdateModuleCommandValidator : AbstractValidator<UpdateModuleCommand>
{
    public UpdateModuleCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("El Id del módulo debe ser mayor que cero.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del módulo es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre del módulo no puede exceder los 100 caracteres.");

        RuleFor(x => x.Description)
            .MaximumLength(250).WithMessage("La descripción del módulo no puede exceder los 250 caracteres.");

        RuleFor(x => x.Active)
            .NotNull().WithMessage("El estado de activación es obligatorio.");
    }
}
