using Mantenimiento.Application.Users.DTOs;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace Mantenimiento.Application.Users.UserCases;

public class GetUserByIdUseCase : IRequestHandler<GetUserByIdQuery, User>
{
    private readonly IAppDbContext _context;

    public GetUserByIdUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<User> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _context.User.FirstOrDefaultAsync(u => u.Id == request.Id && u.DeletedAt == null, cancellationToken);
        if (user is null)
        {
            throw new NotFoundException("User", request.Id);
        }
        return user;
    }
}