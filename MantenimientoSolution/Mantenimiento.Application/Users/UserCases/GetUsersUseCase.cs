using Mantenimiento.Application.Users.DTOs;
using Mantenimiento.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace Mantenimiento.Application.Users.UserCases;

public class GetUsersUseCase : IRequestHandler<GetUsersQuery, IEnumerable<UserResponse>>
{
    private readonly IAppDbContext _context;

    public GetUsersUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<UserResponse>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.User.AsQueryable();

        if (!string.IsNullOrEmpty(request.FullName))
        {
            query = query.Where(u => (u.Name + " " + u.LastName).Contains(request.FullName));
        }

        if (!string.IsNullOrEmpty(request.Email))
        {
            query = query.Where(u => u.Email.Contains(request.Email));
        }

        if (!string.IsNullOrEmpty(request.Phone))
        {
            query = query.Where(u => u.Phone.Contains(request.Phone));
        }

        if (request.Active.HasValue)
        {
            query = query.Where(u => u.Active == request.Active.Value);
        }
        // Exlude deleted users
        query = query.Where(u => u.DeletedAt == null);

        var users = await query.ToListAsync(cancellationToken);

        return users.Select(u => new UserResponse(
            u.Id,
            $"{u.Name} {u.LastName}",
            u.Email,
            u.Phone,
            u.Active,
            u.UpdatedAt
        ));
    }
}