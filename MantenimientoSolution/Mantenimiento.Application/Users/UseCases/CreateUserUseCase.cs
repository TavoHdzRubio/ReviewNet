using Mantenimiento.Application.Common.Interfaces;
using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Users.DTOs;
using Mantenimiento.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Mantenimiento.Application.Users.UseCases;

public class CreateUserUseCase : IRequestHandler<CreateUserCommand, UserResponse>
{
    private readonly IAppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public CreateUserUseCase(IAppDbContext context, IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<UserResponse> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {

        // Email validation
        var existingUser = await _context.User.FirstOrDefaultAsync(u => u.Email == request.Email && u.DeletedAt == null, cancellationToken);
        if (existingUser != null)
        {
            throw new InvalidOperationException($"Un usuario con el '{request.Email}' ya extiste.");
        }
        // Exists profile
        var existingProfile = await _context.Profile.FirstOrDefaultAsync(p => p.Id == request.ProfileId && p.DeletedAt == null, cancellationToken);
        if (existingProfile == null)
        {
            throw new NotFoundException("Profile", request.ProfileId);
        }
        // Password hashing
        var passwordHash = _passwordHasher.Hash(request.Password);

        var user = new User
        {
            Name = request.Name,
            LastName = request.LastName,
            Email = request.Email,
            Phone = request.Phone,
            Active = request.Active,
            ProfileId = request.ProfileId,
            Password = passwordHash
        };

        _context.User.Add(user);
        await _context.SaveChangesAsync(cancellationToken);
        

        return new UserResponse(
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
    }
}