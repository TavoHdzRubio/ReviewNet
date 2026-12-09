using Mantenimiento.Application.Users.DTOs;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace Mantenimiento.Application.Users.UseCases;

public class GetUserByIdUseCase : IRequestHandler<GetUserByIdQuery, UserResponse>
{
    private readonly IAppDbContext _context;

    public GetUserByIdUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<UserResponse> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.User.Where(u => u.Id == request.Id && u.DeletedAt == null)
            .Select(UserProjections.ToResponse)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("User", request.Id);
    }
}