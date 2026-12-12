using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Permissions.DTOs;
using Mantenimiento.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Mantenimiento.Application.Permissions.UseCases;

public class CreatePermissionUseCase : IRequestHandler<CreatePermissionCommand, PermissionResponse>
{
    private readonly IAppDbContext _context;
    private readonly ILogger<CreatePermissionUseCase> _logger;

    public CreatePermissionUseCase(IAppDbContext context, ILogger<CreatePermissionUseCase> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PermissionResponse> Handle(CreatePermissionCommand request, CancellationToken cancellationToken)
    {
        await PermissionRules.EnsureModuleIsAvailableAsync(_context, request.ModuleId, cancellationToken);
        await PermissionRules.EnsureMethodExistsAsync(_context, request.MethodId, cancellationToken);
        await PermissionRules.EnsureUniqueAsync(
            _context, request.ModuleId, request.Name, request.Key, request.MethodId, request.Route,
            null, cancellationToken);

        var permission = new Permission
        {
            Name = request.Name,
            Description = request.Description ?? string.Empty,
            Route = request.Route,
            Key = request.Key,
            MethodId = request.MethodId,
            ModuleId = request.ModuleId,
            Active = request.Active
            // IsSystem se queda en falso: la API nunca crea permisos del sistema.
        };

        _context.Permission.Add(permission);
        await PermissionRules.SaveAsync(
            _context, permission.ModuleId, permission.Name, permission.Key, permission.MethodId, permission.Route,
            null, cancellationToken);

        _logger.LogInformation(
            "Permiso {PermissionId} creado con la clave {Key} en el módulo {ModuleId}",
            permission.Id, permission.Key, permission.ModuleId);

        // Se vuelve a leer para devolver el nombre del módulo y del método y el contador de perfiles.
        return await _context.Permission.FindResponseByIdAsync(permission.Id, cancellationToken)
            ?? throw new NotFoundException("Permission", permission.Id);
    }
}
