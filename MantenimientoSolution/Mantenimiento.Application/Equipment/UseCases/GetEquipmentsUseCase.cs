namespace Mantenimiento.Application.Equipment.UseCases;

using Mantenimiento.Application.Common.Models;
using Mantenimiento.Application.Common.Pagination;
using Mantenimiento.Application.Equipment.DTOs;
using Mantenimiento.Application.Interfaces;
using MediatR;


public class GetEquipmentsUseCase : IRequestHandler<GetEquipmentsRequest, PagedResponse<EquipmentResponse>>
{
    private readonly IAppDbContext _context;

    public GetEquipmentsUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public Task<PagedResponse<EquipmentResponse>> Handle(GetEquipmentsRequest request, CancellationToken ct = default)
    {
        var query = _context.Equipment.AsQueryable();

        if (!string.IsNullOrEmpty(request.Code))
        {
            query = query.Where(e => e.Code.Contains(request.Code));
        }

        if (!string.IsNullOrEmpty(request.Name))
        {
            query = query.Where(e => e.Name.Contains(request.Name));
        }

        if (!string.IsNullOrEmpty(request.Area))
        {
            query = query.Where(e => e.Area.Contains(request.Area));
        }

        if (request.Active.HasValue)
        {
            query = query.Where(e => e.Active == request.Active.Value);
        }

        // Exlude deleted equipment
        query = query.Where(e => e.DeletedAt == null);
        query = query.OrderBy(e => e.Name);

        return query
            .Select(e => new EquipmentResponse(
                e.Id,
                e.Code,
                e.Name,
                e.Area,
                e.Active,
                e.UpdatedAt
            ))
            .ToPagedResponseAsync(
                request.PageNumber ?? PaginationDefaults.PageNumber,
                request.PageSize ?? PaginationDefaults.PageSize,
                ct);
    }
}