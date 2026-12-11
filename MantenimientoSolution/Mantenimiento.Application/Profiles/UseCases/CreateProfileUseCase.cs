using Mantenimiento.Application.Profiles.DTOs;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Mantenimiento.Application.Profiles.UseCases;

public class CreateProfileUseCase : IRequestHandler<CreateProfileCommand, ProfileResponse>
{
    private readonly IAppDbContext _context;
    private readonly ILogger<CreateProfileUseCase> _logger;

    public CreateProfileUseCase(IAppDbContext context, ILogger<CreateProfileUseCase> logger)
    {
        _context = context;
        _logger = logger;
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

        var permissionIds = request.PermissionIds.Distinct().ToList();
        await ProfilePermissionRules.EnsureAssignableAsync(_context, permissionIds, _logger, cancellationToken);

        var profile = new Profile
        {
            Name = request.Name,
            Description = request.Description,
            Active = request.Active
        };
        // Add permissions to the profile
        foreach (var permissionId in permissionIds)
        {
            profile.ProfilePermissions.Add(new ProfilePermission
            {
                PermissionId = permissionId,
                Profile = profile
            });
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