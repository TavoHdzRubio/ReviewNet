using FluentValidation;
using Mantenimiento.Application.Common.Pagination;
using Mantenimiento.Application.Users.DTOs;

namespace Mantenimiento.Application.Users.Validators;

public class GetUsersQueryValidator : AbstractValidator<GetUsersQuery>
{
    public GetUsersQueryValidator()
    {
        RuleFor(x => x.FullName)
            .MaximumLength(100).WithMessage("El nombre completo no puede exceder los 100 caracteres.");

        RuleFor(x => x.Email)
            .MaximumLength(100).WithMessage("El correo electrónico no puede exceder los 100 caracteres.")
            .EmailAddress().WithMessage("El correo electrónico debe ser una dirección de correo válida.");

        RuleFor(x => x.Phone)
            .MaximumLength(20).WithMessage("El número de teléfono no puede exceder los 20 caracteres.");

        this.AddPaginationRules(x => x.PageNumber, x => x.PageSize);
    }
}