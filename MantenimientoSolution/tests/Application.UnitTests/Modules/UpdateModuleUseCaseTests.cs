using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Modules.DTOs;
using Mantenimiento.Application.Modules.UseCases;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Application.UnitTests.Modules;

public sealed class UpdateModuleUseCaseTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    private async Task<ModuleResponse> UpdateAsync(int id, string name)
    {
        await using var context = _database.CreateContext();
        var useCase = new UpdateModuleUseCase(context, NullLogger<UpdateModuleUseCase>.Instance);
        var command = new UpdateModuleCommand { Id = id, Name = name, Description = "Nueva", Active = false };
        return await useCase.Handle(command, CancellationToken.None);
    }

    [Fact]
    public async Task Handle_ValidData_UpdatesModule()
    {
        var module = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(module.Id, "equipment.list");

        var response = await UpdateAsync(module.Id, "Activos");

        Assert.Equal("Activos", response.Name);
        Assert.Equal(1, response.PermissionCount);
        await using var context = _database.CreateContext();
        var saved = await context.Module.SingleAsync();
        Assert.Equal("Activos", saved.Name);
        Assert.Equal("Nueva", saved.Description);
        Assert.False(saved.Active);
    }

    [Fact]
    public async Task Handle_OwnName_IsAllowed()
    {
        var module = await _database.AddModuleAsync("Equipos");

        var response = await UpdateAsync(module.Id, "Equipos");

        Assert.Equal("Equipos", response.Name);
    }

    [Fact]
    public async Task Handle_NameOfAnotherModule_ThrowsConflict()
    {
        await _database.AddModuleAsync("Usuarios");
        var module = await _database.AddModuleAsync("Equipos");

        await Assert.ThrowsAsync<ConflictException>(() => UpdateAsync(module.Id, "Usuarios"));
    }

    [Fact]
    public async Task Handle_UnknownModule_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => UpdateAsync(999, "Equipos"));
    }

    [Fact]
    public async Task Handle_DeletedModule_ThrowsNotFound()
    {
        var module = await _database.AddModuleAsync("Equipos", deletedAt: TestData.PastDate);

        await Assert.ThrowsAsync<NotFoundException>(() => UpdateAsync(module.Id, "Activos"));
    }
}
