using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Modules;
using Mantenimiento.Application.RequestMethods;
using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mantenimiento.Application.Permissions;

// Reglas de negocio de los permisos, compartidas por crear, editar y borrar.
internal static class PermissionRules
{
    // El módulo destino debe existir y no estar borrado (404) y estar activo (400).
    public static async Task EnsureModuleIsAvailableAsync(
        IAppDbContext context, int moduleId, CancellationToken cancellationToken)
    {
        var module = await context.Module.FindModuleForPermissionAsync(moduleId, cancellationToken)
            ?? throw new NotFoundException("Module", moduleId);

        if (!module.Active)
        {
            throw new InvalidOperationException($"El módulo '{module.Name}' está inactivo.");
        }
    }

    public static async Task EnsureMethodExistsAsync(
        IAppDbContext context, int methodId, CancellationToken cancellationToken)
    {
        if (!await context.RequestMethod.ExistsAsync(methodId, cancellationToken))
        {
            throw new NotFoundException("RequestMethod", methodId);
        }
    }

    // Nombre único por módulo, clave única y combinación método + ruta única, entre permisos no borrados.
    public static async Task EnsureUniqueAsync(
        IAppDbContext context, int moduleId, string name, string key, int methodId, string route,
        int? excludedId, CancellationToken cancellationToken)
    {
        if (await context.Permission.NameExistsAsync(moduleId, name, excludedId, cancellationToken))
        {
            throw new ConflictException($"Ya existe un permiso con el nombre '{name}' en el módulo.");
        }

        if (await context.Permission.KeyExistsAsync(key, excludedId, cancellationToken))
        {
            throw new ConflictException($"Ya existe un permiso con la clave '{key}'.");
        }

        if (await context.Permission.MethodRouteExistsAsync(methodId, route, excludedId, cancellationToken))
        {
            throw new ConflictException($"Ya existe un permiso con el mismo método y la ruta '{route}'.");
        }
    }

    // Un permiso del sistema solo admite cambios de nombre y descripción, y siempre activo.
    // El PUT reenvía todos los campos: reenviar los mismos valores no es un cambio.
    public static void EnsureSystemPermissionIsUntouched(
        Permission permission, string key, string route, int methodId, int moduleId, bool? active)
    {
        if (!permission.IsSystem)
        {
            return;
        }

        var changesProtectedField =
            !string.Equals(key, permission.Key, StringComparison.Ordinal)
            || !string.Equals(route, permission.Route, StringComparison.Ordinal)
            || methodId != permission.MethodId
            || moduleId != permission.ModuleId
            || active == false;

        if (changesProtectedField)
        {
            throw new ConflictException(
                $"El permiso '{permission.Key}' es del sistema: solo se pueden editar su nombre y su descripción, y no se puede desactivar.");
        }
    }

    public static void EnsureIsNotSystem(Permission permission)
    {
        if (permission.IsSystem)
        {
            throw new ConflictException($"El permiso '{permission.Key}' es del sistema y no se puede borrar.");
        }
    }

    // Guarda los cambios. Si dos peticiones pasaron a la vez la comprobación previa, el índice único
    // rechaza la segunda y aquí se convierte en un 409 con un mensaje claro.
    public static async Task SaveAsync(
        IAppDbContext context, int moduleId, string name, string key, int methodId, string route,
        int? excludedId, CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Debe ir antes que DbUpdateException, de la que hereda.
            throw new ConflictException("El permiso fue modificado por otra petición. Vuelve a consultarlo e inténtalo de nuevo.");
        }
        catch (DbUpdateException)
        {
            // Se vuelve a consultar para no depender de los códigos de error de un proveedor concreto.
            await EnsureUniqueAsync(context, moduleId, name, key, methodId, route, excludedId, cancellationToken);
            throw;
        }
    }
}
