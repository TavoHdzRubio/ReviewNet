using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Modules.DTOs;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Mantenimiento.Application.Modules.UseCases;

public class DeleteModuleUseCase : IRequestHandler<DeleteModuleCommand>
{
    private readonly IAppDbContext _context;
    private readonly ILogger<DeleteModuleUseCase> _logger;

    public DeleteModuleUseCase(IAppDbContext context, ILogger<DeleteModuleUseCase> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task Handle(DeleteModuleCommand request, CancellationToken cancellationToken)
    {
        var module = await _context.Module.FindForDeleteAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Module", request.Id);

        // Un permiso del sistema protege funciones imprescindibles: mientras exista uno vigente, el módulo no se borra.
        var systemKeys = module.Permissions
            .Where(p => p.DeletedAt == null && p.IsSystem)
            .Select(p => p.Key)
            .ToList();
        if (systemKeys.Count > 0)
        {
            _logger.LogWarning(
                "Intento de borrar el módulo {ModuleId}, que contiene permisos del sistema: {Keys}",
                module.Id, systemKeys);
            throw new ConflictException(
                $"El módulo contiene permisos del sistema y no se puede borrar: {string.Join(", ", systemKeys)}.");
        }

        var deletedAt = DateTime.UtcNow;
        module.DeletedAt = deletedAt;

        // Los permisos que ya estaban borrados conservan su fecha original.
        var permissions = module.Permissions.Where(p => p.DeletedAt == null).ToList();
        foreach (var permission in permissions)
        {
            permission.DeletedAt = deletedAt;
        }

        // La relación con los perfiles se borra físicamente, también la de permisos ya borrados.
        var profilePermissions = module.Permissions.SelectMany(p => p.ProfilePermissions).ToList();
        _context.ProfilePermission.RemoveRange(profilePermissions);

        // Un solo SaveChanges es una transacción: se aplica todo o nada.
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Módulo {ModuleId} borrado: {PermissionCount} permisos marcados y {ProfilePermissionCount} relaciones eliminadas",
            module.Id, permissions.Count, profilePermissions.Count);
    }
}
