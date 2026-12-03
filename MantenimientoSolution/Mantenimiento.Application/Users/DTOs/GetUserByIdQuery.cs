using Mantenimiento.Domain.Entities;
using MediatR;

namespace Mantenimiento.Application.Users.DTOs;

public class GetUserByIdQuery : IRequest<User>
{
    public int Id { get; set; }
}