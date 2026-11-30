using FluentValidation;
using Mantenimiento.Application.MaintenanceOrderStatuses.DTOs;

namespace Mantenimiento.Application.MaintenanceOrderStatuses.Validators;

public class GetMaintenanceOrderStatusRequestValidator : AbstractValidator<GetMaintenanceOrderStatusRequest>
{
    public GetMaintenanceOrderStatusRequestValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(100).WithMessage("El nombre no puede exceder los 100 caracteres.");

        RuleFor(x => x.PageNumber)
            .GreaterThan(0).When(x => x.PageNumber.HasValue).WithMessage("El número de página debe ser mayor que cero.");

        RuleFor(x => x.PageSize)
            .GreaterThan(0).When(x => x.PageSize.HasValue).WithMessage("El tamaño de página debe ser mayor que cero.");
    }
}