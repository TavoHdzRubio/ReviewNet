using Mantenimiento.Application.MaintenanceOrderStatuses.DTOs;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Common.Models;
using Mantenimiento.Application.Common.Pagination;
using MediatR;

namespace Mantenimiento.Application.MaintenanceOrderStatuses.UseCases;

public class GetMaintenanceOrderStatusUseCase : IRequestHandler<GetMaintenanceOrderStatusRequest, PagedResponse<MaintenanceOrderStatusResponse>>
{
    private readonly IAppDbContext _context;

    public GetMaintenanceOrderStatusUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public Task<PagedResponse<MaintenanceOrderStatusResponse>> Handle(GetMaintenanceOrderStatusRequest request, CancellationToken ct = default)
    {
        var query = _context.MaintenanceOrderStatus.AsQueryable();

        if (!string.IsNullOrEmpty(request.Name))
        {
            query = query.Where(x => x.Name.Contains(request.Name));
        }

        // El orden va antes de paginar; si no, se ordenaría solo la página ya cortada.
        return query
            .OrderBy(x => x.Name)
            .Select(x => new MaintenanceOrderStatusResponse(x.Id, x.Name))
            .ToPagedResponseAsync(
                request.PageNumber ?? PaginationDefaults.PageNumber,
                request.PageSize ?? PaginationDefaults.PageSize,
                ct);
    }
}