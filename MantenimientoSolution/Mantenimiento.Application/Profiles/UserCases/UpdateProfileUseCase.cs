using Mantenimiento.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Profiles.DTOs;
using Mantenimiento.Application.Common.Exceptions;

namespace Mantenimiento.Application.Profiles.UserCases;

public class UpdateProfileUseCase : IRequestHandler<UpdateProfileCommand, ProfileResponse>
{
    private readonly IAppDbContext _context;

    public UpdateProfileUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<ProfileResponse> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        var profile = await _context.Profile
            .Include(p => p.ProfilePermissions)
            .FirstOrDefaultAsync(p => p.Id == request.Id && p.DeletedAt == null, cancellationToken);

        if (profile == null)
        {
            throw new NotFoundException("Profile", request.Id);
        }

        profile.Name = request.Name;
        profile.Description = request.Description;
        profile.Active = request.Active;

        // Update permissions
        profile.ProfilePermissions.Clear();
        foreach (var permissionId in request.PermissionIds)
        {
            profile.ProfilePermissions.Add(new ProfilePermission
            {
                ProfileId = profile.Id,
                PermissionId = permissionId
            });
        }

        await _context.SaveChangesAsync(cancellationToken);

        return new ProfileResponse
        (
            profile.Id,
            profile.Name,
            profile.Description,
            profile.Users.Count(u => u != null && u.DeletedAt == null),
            profile.Active,
            profile.UpdatedAt
        );
    }
}