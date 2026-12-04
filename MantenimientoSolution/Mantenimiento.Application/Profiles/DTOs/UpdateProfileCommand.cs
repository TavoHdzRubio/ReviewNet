using MediatR;

namespace Mantenimiento.Application.Profiles.DTOs;

public class UpdateProfileCommand : IRequest<ProfileResponse>
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool Active { get; set; } = true;
    public ICollection<int> PermissionIds { get; set; } = new List<int>();
}