using System.Linq.Expressions;
using FluentValidation;

namespace Mantenimiento.Application.Permissions.Validators;

// Las reglas de los campos de un permiso, compartidas por crear y editar.
// Las longitudes coinciden con PermissionConfigurations.
internal static class PermissionFieldRules
{
    // Dos o más segmentos en minúsculas separados por puntos: modules.create, maintenance-orders.list
    private const string KeyPattern = @"^[a-z][a-z0-9-]*(\.[a-z][a-z0-9-]*)+$";

    // Empieza con / y no lleva espacios, consulta (?) ni fragmento (#). El método va aparte (MethodId).
    private const string RoutePattern = @"^/[^\s?#]*$";

    public static void AddPermissionFieldRules<T>(
        this AbstractValidator<T> validator,
        Expression<Func<T, string>> name,
        Expression<Func<T, string?>> description,
        Expression<Func<T, string>> route,
        Expression<Func<T, int>> methodId,
        Expression<Func<T, string>> key,
        Expression<Func<T, int>> moduleId)
    {
        validator.RuleFor(name)
            .NotEmpty().WithMessage("El nombre del permiso es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre del permiso no puede exceder los 100 caracteres.");

        validator.RuleFor(description)
            .MaximumLength(250).WithMessage("La descripción del permiso no puede exceder los 250 caracteres.");

        validator.RuleFor(route)
            .NotEmpty().WithMessage("La ruta del permiso es obligatoria.")
            .MaximumLength(200).WithMessage("La ruta del permiso no puede exceder los 200 caracteres.")
            .Matches(RoutePattern)
            .WithMessage("La ruta debe empezar con '/' y no puede llevar espacios, '?' ni '#'.");

        validator.RuleFor(methodId)
            .GreaterThan(0).WithMessage("El Id del método debe ser mayor que cero.");

        validator.RuleFor(key)
            .NotEmpty().WithMessage("La clave del permiso es obligatoria.")
            .MaximumLength(100).WithMessage("La clave del permiso no puede exceder los 100 caracteres.")
            .Matches(KeyPattern)
            .WithMessage("La clave debe tener el formato 'modulo.accion' en minúsculas (por ejemplo, modules.create).");

        validator.RuleFor(moduleId)
            .GreaterThan(0).WithMessage("El Id del módulo debe ser mayor que cero.");
    }
}
