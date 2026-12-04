using Mantenimiento.Application.Profiles.DTOs;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Mantenimiento.Application.Profiles.UserCases;

public class CreateProfileUseCase : IRequestHandler<CreateProfileCommand, ProfileResponse>
{
    private readonly IAppDbContext _context;

    public CreateProfileUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<ProfileResponse> Handle(CreateProfileCommand request, CancellationToken cancellationToken)
    {
        // Validation: Check if a profile with the same name already exists
        var existingProfile = await _context.Profile
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Name == request.Name && p.DeletedAt == null, cancellationToken);

        if (existingProfile != null)
        {
            throw new InvalidOperationException($"A profile with the name '{request.Name}' already exists.");
        }

        var profile = new Profile
        {
            Name = request.Name,
            Description = request.Description,
            Active = request.Active
        };
        // Add permissions to the profile
        foreach (var permissionId in request.PermissionIds)
        {
            var permission = await _context.Permission.FindAsync(new object[] { permissionId }, cancellationToken);
            if (permission != null)
            {
                profile.ProfilePermissions.Add(new ProfilePermission
                {
                    PermissionId = permission.Id,
                    Profile = profile
                });
            }
        }

        _context.Profile.Add(profile);
        await _context.SaveChangesAsync(cancellationToken);

        return new ProfileResponse(
            profile.Id,
            profile.Name,
            profile.Description,
            0, // Initial user count
            profile.Active,
            profile.UpdatedAt
        );
    }
}