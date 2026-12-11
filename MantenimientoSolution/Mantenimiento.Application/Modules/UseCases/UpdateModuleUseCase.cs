using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Modules.DTOs;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Mantenimiento.Application.Modules.UseCases;

public class UpdateModuleUseCase : IRequestHandler<UpdateModuleCommand, ModuleResponse>
{
    private readonly IAppDbContext _context;
    private readonly ILogger<UpdateModuleUseCase> _logger;

    public UpdateModuleUseCase(IAppDbContext context, ILogger<UpdateModuleUseCase> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ModuleResponse> Handle(UpdateModuleCommand request, CancellationToken cancellationToken)
    {
        var module = await _context.Module.FindForUpdateAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Module", request.Id);

        await ModuleNameRules.EnsureNameIsFreeAsync(_context, request.Name, request.Id, cancellationToken);

        module.Name = request.Name;
        module.Description = request.Description ?? string.Empty;
        module.Active = request.Active ?? module.Active;
        module.UpdatedAt = DateTime.UtcNow;

        await ModuleNameRules.SaveEnsuringUniqueNameAsync(_context, module.Name, module.Id, cancellationToken);

        _logger.LogInformation("Módulo {ModuleId} editado", module.Id);

        // Se vuelve a leer para devolver PermissionCount calculado por la base de datos.
        return await _context.Module.FindResponseByIdAsync(module.Id, cancellationToken)
            ?? throw new NotFoundException("Module", module.Id);
    }
}
