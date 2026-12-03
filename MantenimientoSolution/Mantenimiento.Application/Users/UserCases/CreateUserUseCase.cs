using Mantenimiento.Application.Users.DTOs;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Mantenimiento.Application.Users.UserCases;

public class CreateUserUseCase : IRequestHandler<CreateUserCommand, UserResponse>
{
    private readonly IAppDbContext _context;

    public CreateUserUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<UserResponse> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {

        // Email validation
        var existingUser = await _context.User.FirstOrDefaultAsync(u => u.Email == request.Email && u.DeletedAt == null, cancellationToken);
        if (existingUser != null)
        {
            throw new InvalidOperationException($"A user with the email '{request.Email}' already exists.");
        }

        var user = new User
        {
            Name = request.Name,
            LastName = request.LastName,
            Email = request.Email,
            Phone = request.Phone,
            Active = request.Active
        };

        await _context.User.AddAsync(user);

        return new UserResponse(
            user.Id,
            user.Active ? $"{user.Name} {user.LastName}" : $"{user.Name} {user.LastName} (Inactive)",
            user.Email,
            user.Phone,
            user.Active,
            user.UpdatedAt
        );
    }
}