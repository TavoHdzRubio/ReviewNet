using FluentValidation;
using Mantenimiento.Application.Profiles.DTOs;

namespace Mantenimiento.Application.Profiles.Validators;

public class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
{
    
    public UpdateProfileCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El Id del perfil es obligatorio.")
            .GreaterThan(0).WithMessage("El Id del perfil debe ser mayor que cero.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre del perfil es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre de perfil no puede exceder los 100 caracteres.");

        RuleFor(x => x.Description)
            .MaximumLength(250).WithMessage("La descripción del perfil no puede exceder los 250 caracteres.");

        RuleFor(x => x.Active)
            .NotNull().WithMessage("El estado de activación es obligatorio.");

        RuleFor(x => x.PermissionIds)
            .NotEmpty().WithMessage("Debe tener al menos un permiso.")
            .ForEach(id => id.GreaterThan(0).WithMessage("El ID del permiso debe ser mayor a cero."))
            // .Must(ids => ids == null || ids.Distinct().Count() == ids.Count).WithMessage("La lista de permisos no debe contener elementos duplicados.")
        ;
    }

}