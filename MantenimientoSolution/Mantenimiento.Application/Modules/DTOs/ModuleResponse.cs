namespace Mantenimiento.Application.Modules.DTOs;

public sealed record ModuleResponse(
    int Id,
    string Name,
    string Description,
    bool Active,
    int PermissionCount,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
