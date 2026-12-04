using Mantenimiento.Application.Profiles.DTOs;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Mantenimiento.Application.Profiles.UserCases;

public class GetProfilesQueryUseCase : IRequestHandler<GetProfilesQuery, IEnumerable<ProfileResponse>>
{
    private readonly IAppDbContext _context;

    public GetProfilesQueryUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProfileResponse>> Handle(GetProfilesQuery request, CancellationToken cancellationToken)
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

        if (request.Page.HasValue && request.PageSize.HasValue)
        {
            var skip = (request.Page.Value - 1) * request.PageSize.Value;
            query = query.Skip(skip).Take(request.PageSize.Value);
        }

        return await query.ToListAsync(cancellationToken);;
    }
}