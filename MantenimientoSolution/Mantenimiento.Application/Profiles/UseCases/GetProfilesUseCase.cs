using Mantenimiento.Application.Profiles.DTOs;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Common.Models;
using Mantenimiento.Application.Common.Pagination;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Mantenimiento.Application.Profiles.UseCases;

public class GetProfilesUseCase : IRequestHandler<GetProfilesQuery, PagedResponse<ProfileResponse>>
{
    private readonly IAppDbContext _context;

    public GetProfilesUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public Task<PagedResponse<ProfileResponse>> Handle(GetProfilesQuery request, CancellationToken cancellationToken)
    {
        var profilesQuery = _context.Profile.AsNoTracking().AsQueryable();

        if (!string.IsNullOrEmpty(request.Name))
        {
            profilesQuery = profilesQuery.Where(p => p.Name.Contains(request.Name));
        }

        if (request.Active.HasValue)
        {
            profilesQuery = profilesQuery.Where(p => p.Active == request.Active.Value);
        }

        var query = from p in profilesQuery
                    where p.DeletedAt == null
                    orderby p.Name
                    select new ProfileResponse(
                        p.Id,
                        p.Name,
                        p.Description,
                        p.Users.Count(u => u != null && u.DeletedAt == null),
                        p.Active,
                        p.UpdatedAt
                    );

        return query.ToPagedResponseAsync(
            request.PageNumber ?? PaginationDefaults.PageNumber,
            request.PageSize ?? PaginationDefaults.PageSize,
            cancellationToken);
    }
}