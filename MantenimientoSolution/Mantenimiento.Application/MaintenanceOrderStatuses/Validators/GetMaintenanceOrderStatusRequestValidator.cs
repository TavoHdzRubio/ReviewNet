using FluentValidation;
using Mantenimiento.Application.Common.Pagination;
using Mantenimiento.Application.MaintenanceOrderStatuses.DTOs;

namespace Mantenimiento.Application.MaintenanceOrderStatuses.Validators;

public class GetMaintenanceOrderStatusRequestValidator : AbstractValidator<GetMaintenanceOrderStatusRequest>
{
    public GetMaintenanceOrderStatusRequestValidator()
    {
        RuleFor(x => x.Name)
            .MaximumLength(100).WithMessage("El nombre no puede exceder los 100 caracteres.");

        this.AddPaginationRules(x => x.PageNumber, x => x.PageSize);
    }
}