using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Permissions.DTOs;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Mantenimiento.Application.Permissions.UseCases;

public class UpdatePermissionUseCase : IRequestHandler<UpdatePermissionCommand, PermissionResponse>
{
    private readonly IAppDbContext _context;
    private readonly ILogger<UpdatePermissionUseCase> _logger;

    public UpdatePermissionUseCase(IAppDbContext context, ILogger<UpdatePermissionUseCase> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PermissionResponse> Handle(UpdatePermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = await _context.Permission.FindForUpdateAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Permission", request.Id);

        PermissionRules.EnsureSystemPermissionIsUntouched(
            permission, request.Key, request.Route, request.MethodId, request.ModuleId, request.Active);

        // El módulo solo debe estar activo si el permiso se mueve a él: editar dentro de un módulo
        // que se desactivó después sigue permitido (para poder corregirlo o reactivarlo).
        var moduleChanged = request.ModuleId != permission.ModuleId;
        if (moduleChanged)
        {
            await PermissionRules.EnsureModuleIsAvailableAsync(_context, request.ModuleId, cancellationToken);
        }

        if (request.MethodId != permission.MethodId)
        {
            await PermissionRules.EnsureMethodExistsAsync(_context, request.MethodId, cancellationToken);
        }

        await PermissionRules.EnsureUniqueAsync(
            _context, request.ModuleId, request.Name, request.Key, request.MethodId, request.Route,
            request.Id, cancellationToken);

        // Cambiar la clave, la ruta o el método puede dejar sin acceso al endpoint que los use.
        if (permission.Key != request.Key || permission.Route != request.Route || permission.MethodId != request.MethodId)
        {
            _logger.LogWarning(
                "Permiso {PermissionId}: cambia de {OldKey} ({OldMethodId} {OldRoute}) a {NewKey} ({NewMethodId} {NewRoute})",
                permission.Id, permission.Key, permission.MethodId, permission.Route,
                request.Key, request.MethodId, request.Route);
        }

        if (moduleChanged)
        {
            _logger.LogInformation(
                "Permiso {PermissionId} pasa del módulo {OldModuleId} al {NewModuleId}",
                permission.Id, permission.ModuleId, request.ModuleId);
        }

        permission.Name = request.Name;
        permission.Description = request.Description ?? string.Empty;
        permission.Route = request.Route;
        permission.Key = request.Key;
        permission.MethodId = request.MethodId;
        permission.ModuleId = request.ModuleId;
        permission.Active = request.Active ?? permission.Active;
        permission.UpdatedAt = DateTime.UtcNow;

        await PermissionRules.SaveAsync(
            _context, permission.ModuleId, permission.Name, permission.Key, permission.MethodId, permission.Route,
            permission.Id, cancellationToken);

        _logger.LogInformation("Permiso {PermissionId} editado", permission.Id);

        // Se vuelve a leer para devolver el nombre del módulo y del método y el contador de perfiles.
        return await _context.Permission.FindResponseByIdAsync(permission.Id, cancellationToken)
            ?? throw new NotFoundException("Permission", permission.Id);
    }
}
