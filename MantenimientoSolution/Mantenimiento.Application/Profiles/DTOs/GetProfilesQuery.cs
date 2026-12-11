using Mantenimiento.Application.Common.Models;
using MediatR;

namespace Mantenimiento.Application.Profiles.DTOs;

public class GetProfilesQuery : IRequest<PagedResponse<ProfileResponse>>
{
    public string? Name { get; set; }
    public bool? Active { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
}