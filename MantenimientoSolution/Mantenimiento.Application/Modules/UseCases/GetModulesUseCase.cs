using Mantenimiento.Application.Common.Models;
using Mantenimiento.Application.Common.Pagination;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Modules.DTOs;
using MediatR;

namespace Mantenimiento.Application.Modules.UseCases;

public class GetModulesUseCase : IRequestHandler<GetModulesQuery, PagedResponse<ModuleResponse>>
{
    private readonly IAppDbContext _context;

    public GetModulesUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public Task<PagedResponse<ModuleResponse>> Handle(GetModulesQuery request, CancellationToken cancellationToken)
    {
        return _context.Module
            .BuildList(request.Name, request.Active)
            .ToPagedResponseAsync(
                request.PageNumber ?? PaginationDefaults.PageNumber,
                request.PageSize ?? PaginationDefaults.PageSize,
                cancellationToken);
    }
}
