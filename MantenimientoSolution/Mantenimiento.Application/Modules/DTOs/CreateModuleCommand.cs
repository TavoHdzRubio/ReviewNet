using MediatR;

namespace Mantenimiento.Application.Modules.DTOs;

public class CreateModuleCommand : IRequest<ModuleResponse>
{
    private string _name = string.Empty;

    // Se recorta al asignarlo, para que el validador y la regla de nombre único vean el valor final.
    public string Name
    {
        get => _name;
        set => _name = value?.Trim() ?? string.Empty;
    }

    public string? Description { get; set; }
    public bool Active { get; set; } = true;
}
