using System.Linq.Expressions;
using FluentValidation;

namespace Mantenimiento.Application.Common.Pagination;

public static class PaginationValidationExtensions
{
    // Las mismas reglas para todos los listados. Un valor ausente es válido: se usa el valor por defecto.
    public static void AddPaginationRules<T>(
        this AbstractValidator<T> validator,
        Expression<Func<T, int?>> pageNumber,
        Expression<Func<T, int?>> pageSize)
    {
        var getPageSize = pageSize.Compile();

        validator.RuleFor(pageNumber)
            .GreaterThan(0).WithMessage("El número de página debe ser mayor que cero.")
            // Evita que (pageNumber - 1) * pageSize desborde un int y llegue un salto negativo a la base.
            .Must((request, number) => number is null
                || (number.Value - 1L) * (getPageSize(request) ?? PaginationDefaults.PageSize) <= int.MaxValue)
            .WithMessage("El número de página es demasiado grande.");

        validator.RuleFor(pageSize)
            .InclusiveBetween(1, PaginationDefaults.MaxPageSize)
            .WithMessage($"El tamaño de página debe estar entre 1 y {PaginationDefaults.MaxPageSize}.");
    }
}
