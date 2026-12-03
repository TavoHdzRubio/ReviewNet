using Mantenimiento.Application.Users.DTOs;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace Mantenimiento.Application.Users.UserCases;

public class DeleteUserUseCase : IRequestHandler<DeleteUserCommand, User?>
{
    private readonly IAppDbContext _context;

    public DeleteUserUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.User.FirstOrDefaultAsync(u => u.Id == request.Id && u.DeletedAt == null, cancellationToken);
        if (user is null)
        {
            throw new NotFoundException("User", request.Id);
        }

        user.DeletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        return user;
    }
}