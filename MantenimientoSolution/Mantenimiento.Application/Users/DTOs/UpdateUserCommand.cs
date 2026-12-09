using MediatR;

namespace Mantenimiento.Application.Users.DTOs;

public sealed class UpdateUserCommand : IRequest<UserResponse>
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public int ProfileId { get; set; }
    public bool Active { get; set; }
}