using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Permissions.DTOs;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Mantenimiento.Application.Permissions.UseCases;

public class DeletePermissionUseCase : IRequestHandler<DeletePermissionCommand>
{
    private readonly IAppDbContext _context;
    private readonly ILogger<DeletePermissionUseCase> _logger;

    public DeletePermissionUseCase(IAppDbContext context, ILogger<DeletePermissionUseCase> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task Handle(DeletePermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = await _context.Permission.FindForDeleteAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Permission", request.Id);

        if (permission.IsSystem)
        {
            _logger.LogWarning("Intento de borrar el permiso del sistema {PermissionId}", permission.Id);
            PermissionRules.EnsureIsNotSystem(permission);
        }

        var now = DateTime.UtcNow;
        permission.DeletedAt = now;
        permission.UpdatedAt = now;

        // La relación con los perfiles se borra físicamente.
        var profilePermissions = permission.ProfilePermissions.ToList();
        _context.ProfilePermission.RemoveRange(profilePermissions);

        // Un solo SaveChanges es una transacción: se aplica todo o nada.
        await PermissionRules.SaveAsync(
            _context, permission.ModuleId, permission.Name, permission.Key, permission.MethodId, permission.Route,
            permission.Id, cancellationToken);

        _logger.LogInformation(
            "Permiso {PermissionId} borrado: {ProfilePermissionCount} relaciones con perfiles eliminadas",
            permission.Id, profilePermissions.Count);
    }
}
