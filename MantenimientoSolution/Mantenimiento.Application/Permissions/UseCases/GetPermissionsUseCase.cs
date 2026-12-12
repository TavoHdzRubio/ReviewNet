using Mantenimiento.Application.Common.Models;
using Mantenimiento.Application.Common.Pagination;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Permissions.DTOs;
using MediatR;

namespace Mantenimiento.Application.Permissions.UseCases;

public class GetPermissionsUseCase : IRequestHandler<GetPermissionsQuery, PagedResponse<PermissionResponse>>
{
    private readonly IAppDbContext _context;

    public GetPermissionsUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public Task<PagedResponse<PermissionResponse>> Handle(GetPermissionsQuery request, CancellationToken cancellationToken)
    {
        return _context.Permission
            .BuildList(request.Name, request.ModuleId, request.MethodId, request.Active)
            .ToPagedResponseAsync(
                request.PageNumber ?? PaginationDefaults.PageNumber,
                request.PageSize ?? PaginationDefaults.PageSize,
                cancellationToken);
    }
}
