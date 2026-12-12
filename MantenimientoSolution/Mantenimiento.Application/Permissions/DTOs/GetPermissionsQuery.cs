using Mantenimiento.Application.Common.Models;
using MediatR;

namespace Mantenimiento.Application.Permissions.DTOs;

public class GetPermissionsQuery : IRequest<PagedResponse<PermissionResponse>>
{
    private string? _name;

    public string? Name
    {
        get => _name;
        set => _name = value?.Trim();
    }

    public int? ModuleId { get; set; }
    public int? MethodId { get; set; }

    // null: devuelve activos e inactivos.
    public bool? Active { get; set; }

    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
}
