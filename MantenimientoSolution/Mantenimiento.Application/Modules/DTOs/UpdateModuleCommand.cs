using MediatR;

namespace Mantenimiento.Application.Modules.DTOs;

public class UpdateModuleCommand : IRequest<ModuleResponse>
{
    private string _name = string.Empty;

    public int Id { get; set; }

    public string Name
    {
        get => _name;
        set => _name = value?.Trim() ?? string.Empty;
    }

    public string? Description { get; set; }

    // Anulable a propósito: si fuera bool, omitirlo en el PUT cambiaría el estado sin querer.
    public bool? Active { get; set; }
}
