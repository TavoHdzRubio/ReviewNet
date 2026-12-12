using Mantenimiento.Application.Common.Models;
using Mantenimiento.Application.Common.Pagination;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.RequestMethods.DTOs;
using MediatR;

namespace Mantenimiento.Application.RequestMethods.UseCases;

public class GetRequestMethodsUseCase : IRequestHandler<GetRequestMethodsQuery, PagedResponse<RequestMethodResponse>>
{
    private readonly IAppDbContext _context;

    public GetRequestMethodsUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public Task<PagedResponse<RequestMethodResponse>> Handle(
        GetRequestMethodsQuery request, CancellationToken cancellationToken)
    {
        return _context.RequestMethod
            .BuildList(request.Name)
            .ToPagedResponseAsync(
                request.PageNumber ?? PaginationDefaults.PageNumber,
                request.PageSize ?? PaginationDefaults.PageSize,
                cancellationToken);
    }
}
