namespace Mantenimiento.Application.Equipment.Validators;

using FluentValidation;
using Mantenimiento.Application.Equipment.DTOs;

public class DeleteEquipmentRequestValidator : AbstractValidator<DeleteEquipmentRequest>
{
    public DeleteEquipmentRequestValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("El Id del equipo debe ser mayor que cero.");
    }
}