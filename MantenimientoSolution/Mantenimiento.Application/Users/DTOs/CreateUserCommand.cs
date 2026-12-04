using MediatR;

namespace Mantenimiento.Application.Users.DTOs;

public sealed record CreateUserCommand(
    string Name,
    string LastName,
    string Email,
    string Phone,
    string Password,
    bool Active
): IRequest<UserResponse>;