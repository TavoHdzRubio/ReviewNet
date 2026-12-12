using Mantenimiento.Application.Permissions.DTOs;
using Mantenimiento.Domain.Entities;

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
        throw new NotImplementedException();
    }

    public static Task<PermissionResponse?> FindResponseByIdAsync(
        this IQueryable<Permission> permissions, int id, CancellationToken cancellationToken)
    {
        // TODO(manual): proyectar a PermissionResponse un permiso no borrado con ese id (con su módulo, su método
        // y ProfileCount), o null si no existe.
        throw new NotImplementedException();
    }

    public static Task<bool> NameExistsAsync(
        this IQueryable<Permission> permissions, int moduleId, string name, int? excludedId,
        CancellationToken cancellationToken)
    {
        // TODO(manual): saber si otro permiso no borrado del mismo módulo (que no sea excludedId) usa ese nombre.
        throw new NotImplementedException();
    }

    public static Task<bool> KeyExistsAsync(
        this IQueryable<Permission> permissions, string key, int? excludedId, CancellationToken cancellationToken)
    {
        // TODO(manual): saber si otro permiso no borrado (que no sea excludedId) usa esa clave.
        throw new NotImplementedException();
    }

    public static Task<bool> MethodRouteExistsAsync(
        this IQueryable<Permission> permissions, int methodId, string route, int? excludedId,
        CancellationToken cancellationToken)
    {
        // TODO(manual): saber si otro permiso no borrado (que no sea excludedId) usa esa misma combinación
        // de método y ruta.
        throw new NotImplementedException();
    }

    public static Task<Permission?> FindForUpdateAsync(
        this IQueryable<Permission> permissions, int id, CancellationToken cancellationToken)
    {
        // TODO(manual): traer el permiso no borrado con ese id, con seguimiento (sin proyectar), o null.
        throw new NotImplementedException();
    }

    public static Task<Permission?> FindForDeleteAsync(
        this IQueryable<Permission> permissions, int id, CancellationToken cancellationToken)
    {
        // TODO(manual): traer el permiso no borrado con ese id junto con sus relaciones con perfiles
        // (ProfilePermissions), con seguimiento, o null.
        throw new NotImplementedException();
    }
}
