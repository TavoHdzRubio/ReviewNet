using MediatR;

namespace Mantenimiento.Application.Profiles.DTOs;

public sealed record CreateProfileCommand(
    string Name,
    string Description,
    bool Active,
    ICollection<int> PermissionIds
) : IRequest<ProfileResponse>;