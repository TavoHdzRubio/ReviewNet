using Mantenimiento.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Profiles.DTOs;
using Mantenimiento.Application.Common.Exceptions;

namespace Mantenimiento.Application.Profiles.UserCases;

public class DeleteProfileUseCase : IRequestHandler<DeleteProfileCommand, ProfileResponse>
{
    private readonly IAppDbContext _context;

    public DeleteProfileUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<ProfileResponse> Handle(DeleteProfileCommand request, CancellationToken cancellationToken)
    {
        var profile = await _context.Profile
            .FirstOrDefaultAsync(p => p.Id == request.Id && p.DeletedAt == null, cancellationToken);

        if (profile == null)
        {
            throw new NotFoundException("Profile", request.Id);
        }

        // Can´t delete a profile if it has associated users
        var hasUsers = await _context.User.AnyAsync(u => u.ProfileId == profile.Id && u.DeletedAt == null, cancellationToken);
        if (hasUsers)
        {
            throw new InvalidOperationException($"Cannot delete profile '{profile.Name}' because it has associated users.");
        }

        profile.DeletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return new ProfileResponse
        (
            profile.Id,
            profile.Name,
            profile.Description,
            0, // User count is 0 since the profile is deleted
            profile.Active,
            profile.UpdatedAt
        );
    }
}