using MediatR;

namespace Mantenimiento.Application.Permissions.DTOs;

public class UpdatePermissionCommand : IRequest<PermissionResponse>
{
    private string _name = string.Empty;
    private string _route = string.Empty;
    private string _key = string.Empty;

    public int Id { get; set; }

    public string Name
    {
        get => _name;
        set => _name = value?.Trim() ?? string.Empty;
    }

    public string? Description { get; set; }

    public string Route
    {
        get => _route;
        set => _route = value?.Trim() ?? string.Empty;
    }

    public int MethodId { get; set; }

    public string Key
    {
        get => _key;
        set => _key = value?.Trim() ?? string.Empty;
    }

    // Anulable a propósito: si fuera bool, omitirlo en el PUT cambiaría el estado sin querer.
    public bool? Active { get; set; }

    public int ModuleId { get; set; }
}
