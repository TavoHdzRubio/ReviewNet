using Mantenimiento.Application.Users.DTOs;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Users;
using Mantenimiento.Application.Common.Models;
using Mantenimiento.Application.Common.Pagination;
using MediatR;

namespace Mantenimiento.Application.Users.UseCases;

public class GetUsersUseCase : IRequestHandler<GetUsersQuery, PagedResponse<UserResponse>>
{
    private readonly IAppDbContext _context;

    public GetUsersUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public Task<PagedResponse<UserResponse>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.User.AsQueryable(); // .Include(u => u.Profile).AsNoTracking()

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
        query = query.OrderBy(u => u.Name + " " + u.LastName);

        return query.Select(UserProjections.ToResponse).ToPagedResponseAsync(
            request.PageNumber ?? PaginationDefaults.PageNumber,
            request.PageSize ?? PaginationDefaults.PageSize,
            cancellationToken);
    }
}