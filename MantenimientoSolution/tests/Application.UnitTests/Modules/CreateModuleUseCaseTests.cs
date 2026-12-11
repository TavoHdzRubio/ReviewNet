using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Modules.DTOs;
using Mantenimiento.Application.Modules.UseCases;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Application.UnitTests.Modules;

public sealed class CreateModuleUseCaseTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    private async Task<ModuleResponse> CreateAsync(CreateModuleCommand command)
    {
        await using var context = _database.CreateContext();
        var useCase = new CreateModuleUseCase(context, NullLogger<CreateModuleUseCase>.Instance);
        return await useCase.Handle(command, CancellationToken.None);
    }

    [Fact]
    public async Task Handle_ValidData_CreatesModule()
    {
        var response = await CreateAsync(new CreateModuleCommand { Name = "Equipos", Description = "Activos" });

        Assert.True(response.Id > 0);
        Assert.Equal(0, response.PermissionCount);
        await using var context = _database.CreateContext();
        var module = await context.Module.SingleAsync();
        Assert.Equal("Equipos", module.Name);
        Assert.Equal("Activos", module.Description);
        Assert.True(module.Active);
    }

    [Fact]
    public async Task Handle_NameInUse_ThrowsConflict()
    {
        await _database.AddModuleAsync("Equipos");

        await Assert.ThrowsAsync<ConflictException>(
            () => CreateAsync(new CreateModuleCommand { Name = "Equipos" }));
    }

    [Fact]
    public async Task Handle_NameOfInactiveModule_ThrowsConflict()
    {
        await _database.AddModuleAsync("Equipos", active: false);

        await Assert.ThrowsAsync<ConflictException>(
            () => CreateAsync(new CreateModuleCommand { Name = "Equipos" }));
    }

    [Fact]
    public async Task Handle_NameOfDeletedModule_CreatesModule()
    {
        await _database.AddModuleAsync("Equipos", deletedAt: TestData.PastDate);

        var response = await CreateAsync(new CreateModuleCommand { Name = "Equipos" });

        Assert.Equal("Equipos", response.Name);
    }

    [Fact]
    public async Task Handle_NameWithSurroundingSpaces_ComparesTrimmedName()
    {
        await _database.AddModuleAsync("Equipos");

        await Assert.ThrowsAsync<ConflictException>(
            () => CreateAsync(new CreateModuleCommand { Name = "  Equipos  " }));
    }

    [Fact]
    public async Task UniqueIndex_DuplicateNameAmongNotDeleted_IsRejected()
    {
        await _database.AddModuleAsync("Equipos");

        await Assert.ThrowsAsync<DbUpdateException>(() => _database.AddModuleAsync("Equipos"));
    }
}
