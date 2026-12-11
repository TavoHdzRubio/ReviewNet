using Mantenimiento.Application.Interfaces;
using Mantenimiento.Application.Modules.DTOs;
using Mantenimiento.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Mantenimiento.Application.Modules.UseCases;

public class CreateModuleUseCase : IRequestHandler<CreateModuleCommand, ModuleResponse>
{
    private readonly IAppDbContext _context;
    private readonly ILogger<CreateModuleUseCase> _logger;

    public CreateModuleUseCase(IAppDbContext context, ILogger<CreateModuleUseCase> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ModuleResponse> Handle(CreateModuleCommand request, CancellationToken cancellationToken)
    {
        await ModuleNameRules.EnsureNameIsFreeAsync(_context, request.Name, null, cancellationToken);

        var module = new Module
        {
            Name = request.Name,
            Description = request.Description ?? string.Empty,
            Active = request.Active
        };

        _context.Module.Add(module);
        await ModuleNameRules.SaveEnsuringUniqueNameAsync(_context, module.Name, null, cancellationToken);

        _logger.LogInformation("Módulo {ModuleId} creado", module.Id);

        return new ModuleResponse(
            module.Id,
            module.Name,
            module.Description,
            module.Active,
            0, // Un módulo nuevo aún no tiene permisos
            module.CreatedAt,
            module.UpdatedAt
        );
    }
}
