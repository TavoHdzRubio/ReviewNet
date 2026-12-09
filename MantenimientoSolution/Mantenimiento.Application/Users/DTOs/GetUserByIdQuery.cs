using Mantenimiento.Domain.Entities;
using MediatR;

namespace Mantenimiento.Application.Users.DTOs;

public class GetUserByIdQuery : IRequest<UserResponse>
{
    public int Id { get; set; }
}