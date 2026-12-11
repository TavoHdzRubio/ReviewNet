using Mantenimiento.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace Mantenimiento.Application.Profiles;

// Regla compartida por crear y editar: no se asignan permisos inexistentes o borrados.
internal static class ProfilePermissionRules
{
    public static async Task EnsureAssignableAsync(
        IAppDbContext context,
        IReadOnlyCollection<int> permissionIds,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        var unavailable = await context.Permission
            .FindUnavailablePermissionIdsAsync(permissionIds, cancellationToken);

        if (unavailable.Count == 0)
        {
            return;
        }

        var ids = string.Join(", ", unavailable);
        logger.LogWarning("Perfil rechazado por permisos no asignables: {PermissionIds}", ids);
        throw new InvalidOperationException($"Los siguientes permisos no existen o fueron eliminados: {ids}.");
    }
}
