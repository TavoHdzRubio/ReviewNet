using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mantenimiento.Application.Profiles;

internal static class ProfileQueries
{
    public static async Task<List<int>> FindUnavailablePermissionIdsAsync(
        this IQueryable<Permission> permissions,
        IReadOnlyCollection<int> permissionIds,
        CancellationToken cancellationToken)
    {
        // TODO(manual): devolver los ids de permissionIds que NO se pueden asignar a un perfil, es decir,
        // los que no existen o están borrados. Un permiso inactivo sí se puede asignar. Idealmente
        // con una sola consulta a la base de datos.
        List<int> availablePermissions = await permissions.Where(p => p.DeletedAt == null && permissionIds.Contains(p.Id))
            .Select(p => p.Id).ToListAsync(cancellationToken);
        return permissionIds.Where(p => !availablePermissions.Contains(p)).ToList();
    }
}
