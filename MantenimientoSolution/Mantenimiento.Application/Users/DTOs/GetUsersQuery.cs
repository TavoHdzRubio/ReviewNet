using Mantenimiento.Application.Common.Models;
using MediatR;

namespace Mantenimiento.Application.Users.DTOs;

public class GetUsersQuery : IRequest<PagedResponse<UserResponse>>
{
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public bool? Active { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
}