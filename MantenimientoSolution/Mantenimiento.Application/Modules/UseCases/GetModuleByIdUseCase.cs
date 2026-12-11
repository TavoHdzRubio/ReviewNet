using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Modules.DTOs;
using MediatR;

namespace Mantenimiento.Application.Modules.UseCases;

public class GetModuleByIdUseCase : IRequestHandler<GetModuleByIdQuery, ModuleResponse>
{
    private readonly IAppDbContext _context;

    public GetModuleByIdUseCase(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<ModuleResponse> Handle(GetModuleByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Module.FindResponseByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Module", request.Id);
    }
}
