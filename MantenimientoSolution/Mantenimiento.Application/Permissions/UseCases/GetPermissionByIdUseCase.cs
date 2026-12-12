using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Permissions.DTOs;
using MediatR;

namespace Mantenimiento.Application.Permissions.UseCases;

public class GetPermissionByIdUseCase : IRequestHandler<GetPermissionByIdQuery, PermissionResponse>
{
    private readonly IAppDbContext _context;

    public GetPermissionByIdUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<PermissionResponse> Handle(GetPermissionByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Permission.FindResponseByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Permission", request.Id);
    }
}
