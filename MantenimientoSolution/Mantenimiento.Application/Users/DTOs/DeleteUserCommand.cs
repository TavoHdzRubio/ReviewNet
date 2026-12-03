using Mantenimiento.Domain.Entities;
using MediatR;

namespace Mantenimiento.Application.Users.DTOs;

public sealed record DeleteUserCommand(
    int Id
): IRequest<User?>;