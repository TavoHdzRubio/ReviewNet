using FluentValidation;
using Mantenimiento.Application.Modules.DTOs;

namespace Mantenimiento.Application.Modules.Validators;

public class CreateModuleCommandValidator : AbstractValidator<CreateModuleCommand>
{
    public CreateModuleCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del módulo es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre del módulo no puede exceder los 100 caracteres.");

        RuleFor(x => x.Description)
            .MaximumLength(250).WithMessage("La descripción del módulo no puede exceder los 250 caracteres.");
    }
}
