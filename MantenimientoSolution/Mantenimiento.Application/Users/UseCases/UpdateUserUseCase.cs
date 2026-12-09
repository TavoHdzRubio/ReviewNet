using Mantenimiento.Application.Users.DTOs;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace Mantenimiento.Application.Users.UseCases;

public class UpdateUserUseCase : IRequestHandler<UpdateUserCommand, UserResponse>
{
    private readonly IAppDbContext _context;

    public UpdateUserUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<UserResponse> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.User.FirstOrDefaultAsync(u => u.Id == request.Id && u.DeletedAt == null, cancellationToken);
        if (user is null)
        {
            throw new NotFoundException("User", request.Id);
        }
        // Email validation
        var existingUser = await _context.User.FirstOrDefaultAsync(u => u.Email == request.Email && u.Id != request.Id && u.DeletedAt == null, cancellationToken);
        if (existingUser != null)
        {
            throw new InvalidOperationException($"Un usuario con correo '{request.Email}' ya existe.");
        }
        // Exists profile
        var existingProfile = await _context.Profile.FirstOrDefaultAsync(p => p.Id == request.ProfileId && p.DeletedAt == null, cancellationToken);
        if (existingProfile == null)
        {
            throw new NotFoundException("Profile", request.ProfileId);
        }

        user.Name = request.Name;
        user.LastName = request.LastName;
        user.Email = request.Email;
        user.Phone = request.Phone;
        user.Active = request.Active;
        user.ProfileId = request.ProfileId;
        user.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        var userResponse = new UserResponse(
            user.Id,
            user.Name,
            user.LastName,
            user.Email,
            user.Phone,
            user.Active,
            user.UpdatedAt,
            user.LastLogin,
            user.ProfileId,
            existingProfile.Name
        );

        return userResponse;
    }
}