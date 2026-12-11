using Mantenimiento.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Profiles.DTOs;
using Mantenimiento.Application.Common.Exceptions;
using Microsoft.Extensions.Logging;

namespace Mantenimiento.Application.Profiles.UseCases;

public class UpdateProfileUseCase : IRequestHandler<UpdateProfileCommand, ProfileResponse>
{
    private readonly IAppDbContext _context;
    private readonly ILogger<UpdateProfileUseCase> _logger;

    public UpdateProfileUseCase(IAppDbContext context, ILogger<UpdateProfileUseCase> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ProfileResponse> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        var profile = await _context.Profile
            .Include(p => p.ProfilePermissions) // .Include(p => p.Users)
            .FirstOrDefaultAsync(p => p.Id == request.Id && p.DeletedAt == null, cancellationToken);
        if (profile == null)
        {
            throw new NotFoundException("Profile", request.Id);
        }

        // Validation: Check if a profile with the same name already exists
        var nameTaken = await _context.Profile.AnyAsync(
            p => p.Name == request.Name && p.Id != request.Id && p.DeletedAt == null,
            cancellationToken);
        if (nameTaken)
        {
            throw new InvalidOperationException($"Un perfil con el nombre de '{request.Name}' ya existe.");
        }

        var requestedIds = request.PermissionIds.Distinct().ToHashSet();
        await ProfilePermissionRules.EnsureAssignableAsync(_context, requestedIds, _logger, cancellationToken);

        profile.Name = request.Name;
        profile.Description = request.Description;
        profile.Active = request.Active;
        profile.UpdatedAt = DateTime.UtcNow;

        // Permissions: apply only the difference instead of deleting everything and reinserting
        var currentIds = profile.ProfilePermissions.Select(pp => pp.PermissionId).ToHashSet();
        var toRemove = profile.ProfilePermissions.Where(pp => !requestedIds.Contains(pp.PermissionId)).ToList();
        _context.ProfilePermission.RemoveRange(toRemove);
        foreach (var permissionId in requestedIds.Except(currentIds))
        {
            profile.ProfilePermissions.Add(new ProfilePermission { PermissionId = permissionId });
        }
        await _context.SaveChangesAsync(cancellationToken);

        // The counting id perforrmed by SQL, without loading users
        // El conteo lo hace SQL, sin cargar usuarios
        var userCount = await _context.User.CountAsync(u => u.ProfileId == profile.Id && u.DeletedAt == null, cancellationToken);
        return new ProfileResponse
        (
            profile.Id,
            profile.Name,
            profile.Description,
            userCount,
            profile.Active,
            profile.UpdatedAt
        );
    }
}