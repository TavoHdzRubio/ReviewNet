using Mantenimiento.Application.Common.Models;
using MediatR;

namespace Mantenimiento.Application.Modules.DTOs;

public class GetModulesQuery : IRequest<PagedResponse<ModuleResponse>>
{
    private string? _name;

    public string? Name
    {
        get => _name;
        set => _name = value?.Trim();
    }

    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
}
