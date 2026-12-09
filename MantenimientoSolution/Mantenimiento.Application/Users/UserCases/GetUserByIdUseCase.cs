using Mantenimiento.Application.Users.DTOs;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace Mantenimiento.Application.Users.UserCases;

public class GetUserByIdUseCase : IRequestHandler<GetUserByIdQuery, UserResponse>
{
    private readonly IAppDbContext _context;

    public GetUserByIdUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<UserResponse> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var query = from u in _context.User join p in _context.Profile on u.ProfileId equals p.Id
                    where u.Id == request.Id && u.DeletedAt == null
                    select new UserResponse(
                        u.Id,
                        u.Name,
                        u.LastName,
                        u.Email,
                        u.Phone,
                        u.Active,
                        u.CreatedAt,
                        u.LastLogin,
                        p.Id,
                        p.Name
                    );
        var user = await query.FirstOrDefaultAsync(cancellationToken) ?? throw new NotFoundException("User", request.Id);
        return user;
    }
}