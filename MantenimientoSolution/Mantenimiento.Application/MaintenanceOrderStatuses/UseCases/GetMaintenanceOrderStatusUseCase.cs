using Mantenimiento.Application.MaintenanceOrderStatuses.DTOs;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace Mantenimiento.Application.MaintenanceOrderStatuses.UseCases;

public class GetMaintenanceOrderStatusUseCase : IRequestHandler<GetMaintenanceOrderStatusRequest, IEnumerable<MaintenanceOrderStatusResponse>>
{
    private readonly IAppDbContext _context;

    public GetMaintenanceOrderStatusUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MaintenanceOrderStatusResponse>> Handle(GetMaintenanceOrderStatusRequest request, CancellationToken ct = default)
    {
        var query = _context.MaintenanceOrderStatus.AsQueryable();

        if (!string.IsNullOrEmpty(request.Name))
        {
            query = query.Where(x => x.Name.Contains(request.Name));
        }

        if (request.PageNumber.HasValue && request.PageSize.HasValue)
        {
            query = query.Skip((request.PageNumber.Value - 1) * request.PageSize.Value)
                         .Take(request.PageSize.Value);
        }

        query = query.OrderBy(x => x.Name);

        IEnumerable<MaintenanceOrderStatus> result = await query.ToListAsync(ct);
        return result.Select(x => new MaintenanceOrderStatusResponse(x.Id, x.Name));
    }
}