using FluentValidation;
using Mantenimiento.Application.Profiles.DTOs;

namespace Mantenimiento.Application.Profiles.Validators;

public class DeleteProfileCommandValidator : AbstractValidator<DeleteProfileCommand>
{
    public DeleteProfileCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El Id del perfil es obligatorio.")
            .GreaterThan(0).WithMessage("El Id del perfil debe ser mayor que cero.");
    }
}