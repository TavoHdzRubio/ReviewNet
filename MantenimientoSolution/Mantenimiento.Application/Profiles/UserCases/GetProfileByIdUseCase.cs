using Mantenimiento.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Profiles.DTOs;
using Mantenimiento.Application.Common.Exceptions;

namespace Mantenimiento.Application.Profiles.UserCases;

public class GetProfileByIdUseCase : IRequestHandler<GetProfileByIdQuery, Profile>
{
    private readonly IAppDbContext _context;

    public GetProfileByIdUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Profile> Handle(GetProfileByIdQuery request, CancellationToken cancellationToken)
    {
        var profile = await _context.Profile.AsNoTracking()
            .Include(p => p.ProfilePermissions)
            .ThenInclude(pp => pp.Permission)
            .FirstOrDefaultAsync(p => p.Id == request.Id && p.DeletedAt == null, cancellationToken);

        if (profile == null)
        {
            throw new NotFoundException("Profile", request.Id);
        }

        return profile;
    }
}