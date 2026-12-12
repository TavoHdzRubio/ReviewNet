namespace Mantenimiento.Application.Permissions.DTOs;

public sealed record PermissionResponse(
    int Id,
    string Name,
    string Description,
    string Route,
    string Key,
    int MethodId,
    string MethodName,
    bool Active,
    bool IsSystem,
    int ModuleId,
    string ModuleName,
    int ProfileCount,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
