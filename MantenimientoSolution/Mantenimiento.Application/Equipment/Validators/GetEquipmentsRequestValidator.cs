namespace Mantenimiento.Application.Equipment.Validators;

using FluentValidation;
using Mantenimiento.Application.Common.Pagination;
using Mantenimiento.Application.Equipment.DTOs;

public class GetEquipmentsRequestValidator : AbstractValidator<GetEquipmentsRequest>
{
    public GetEquipmentsRequestValidator()
    {
        this.AddPaginationRules(x => x.PageNumber, x => x.PageSize);
    }
}