using MediatR;

namespace Mantenimiento.Application.Permissions.DTOs;

public class CreatePermissionCommand : IRequest<PermissionResponse>
{
    private string _name = string.Empty;
    private string _route = string.Empty;
    private string _key = string.Empty;

    // Los textos se recortan al asignarlos, para que el validador y las reglas de unicidad vean el valor final.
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

    public bool Active { get; set; } = true;
    public int ModuleId { get; set; }

    // IsSystem no existe aquí a propósito: la API nunca crea permisos del sistema.
}
