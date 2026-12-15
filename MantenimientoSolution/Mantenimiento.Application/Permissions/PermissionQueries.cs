using System.Linq.Expressions;
using Mantenimiento.Application.Permissions.DTOs;
using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mantenimiento.Application.Permissions;

// Todas las consultas de permisos viven aquí, para no repetirlas entre casos de uso.
internal static class PermissionQueries
{
    public static IQueryable<PermissionResponse> BuildList(
        this IQueryable<Permission> permissions, string? name, int? moduleId, int? methodId, bool? active)
    {
        // TODO(manual): excluir los borrados y aplicar solo los filtros que vengan: name (coincidencia parcial),
        // moduleId, methodId y active. Ordenar por nombre del módulo y luego por nombre del permiso, y
        // proyectar a PermissionResponse (con ModuleName, MethodName, IsSystem y ProfileCount).
        // Devuelve la consulta sin ejecutarla: la paginación la ejecuta.
        permissions = permissions.Where(p => p.DeletedAt == null);
        if (!string.IsNullOrEmpty(name))
        {
            permissions = permissions.Where(p => p.Name.Contains(name));
        }
        if (moduleId.HasValue)
        {
            permissions = permissions.Where(p => p.ModuleId == moduleId);
        }
        if (methodId.HasValue)
        {
            permissions = permissions.Where(p => p.MethodId == methodId);
        }
        if (active.HasValue)
        {
            permissions = permissions.Where(p => p.Active == active);
        }
        permissions = permissions.OrderBy(p => p.Module.Name).ThenBy(p => p.Name);
        return permissions.Select(ToResponse);
    }

    public static Task<PermissionResponse?> FindResponseByIdAsync(
        this IQueryable<Permission> permissions, int id, CancellationToken cancellationToken)
    {
        // TODO(manual): proyectar a PermissionResponse un permiso no borrado con ese id (con su módulo, su método
        // y ProfileCount), o null si no existe.
        return permissions.Where(p => p.Id == id && p.DeletedAt == null).Select(ToResponse)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public static Task<bool> NameExistsAsync(
        this IQueryable<Permission> permissions, int moduleId, string name, int? excludedId,
        CancellationToken cancellationToken)
    {
        // TODO(manual): saber si otro permiso no borrado del mismo módulo (que no sea excludedId) usa ese nombre.
        permissions = permissions.Where(p => p.Name == name && p.ModuleId == moduleId && p.DeletedAt == null);
        if (excludedId.HasValue)
        {
            permissions = permissions.Where(p => p.Id != excludedId);
        }
        return permissions.AnyAsync(cancellationToken);
    }

    public static Task<bool> KeyExistsAsync(
        this IQueryable<Permission> permissions, string key, int? excludedId, CancellationToken cancellationToken)
    {
        // TODO(manual): saber si otro permiso no borrado (que no sea excludedId) usa esa clave.
        return permissions.AnyAsync(p => p.Key == key && p.DeletedAt == null && p.Id != excludedId, cancellationToken);
    }

    public static Task<bool> MethodRouteExistsAsync(
        this IQueryable<Permission> permissions, int methodId, string route, int? excludedId,
        CancellationToken cancellationToken)
    {
        // TODO(manual): saber si otro permiso no borrado (que no sea excludedId) usa esa misma combinación
        // de método y ruta.
        return permissions.AnyAsync(p => p.MethodId == methodId && p.Route == route && p.Id != excludedId && p.DeletedAt == null, cancellationToken);
    }

    public static Task<Permission?> FindForUpdateAsync(
        this IQueryable<Permission> permissions, int id, CancellationToken cancellationToken)
    {
        // TODO(manual): traer el permiso no borrado con ese id, con seguimiento (sin proyectar), o null.
        return permissions.SingleOrDefaultAsync(p => p.Id == id && p.DeletedAt == null, cancellationToken);
    }

    public static Task<Permission?> FindForDeleteAsync(
        this IQueryable<Permission> permissions, int id, CancellationToken cancellationToken)
    {
        // TODO(manual): traer el permiso no borrado con ese id junto con sus relaciones con perfiles
        // (ProfilePermissions), con seguimiento, o null.
        return permissions.Where(p => p.Id == id && p.DeletedAt == null).Include(p => p.ProfilePermissions)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public static readonly Expression<Func<Permission, PermissionResponse>> ToResponse = p => new PermissionResponse(
        p.Id,
        p.Name,
        p.Description,
        p.Route,
        p.Key,
        p.MethodId,
        p.Method.Name,
        p.Active,
        p.IsSystem,
        p.ModuleId,
        p.Module.Name,
        p.ProfilePermissions.Count(),
        p.CreatedAt,
        p.UpdatedAt
    );

}
