using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Modules.DTOs;
using Mantenimiento.Application.Modules.UseCases;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Application.UnitTests.Modules;

public sealed class DeleteModuleUseCaseTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    private async Task DeleteAsync(int id)
    {
        await using var context = _database.CreateContext();
        var useCase = new DeleteModuleUseCase(context, NullLogger<DeleteModuleUseCase>.Instance);
        await useCase.Handle(new DeleteModuleCommand(id), CancellationToken.None);
    }

    [Fact]
    public async Task Handle_ModuleWithPermissions_MarksModuleAndPermissions()
    {
        var module = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(module.Id, "equipment.list");

        await DeleteAsync(module.Id);

        await using var context = _database.CreateContext();
        var deletedModule = await context.Module.SingleAsync();
        var permission = await context.Permission.SingleAsync();
        Assert.NotNull(deletedModule.DeletedAt);
        Assert.Equal(deletedModule.DeletedAt, permission.DeletedAt);
    }

    [Fact]
    public async Task Handle_AlreadyDeletedPermission_KeepsItsDeletionDate()
    {
        var module = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(module.Id, "equipment.list", deletedAt: TestData.PastDate);

        await DeleteAsync(module.Id);

        await using var context = _database.CreateContext();
        var permission = await context.Permission.SingleAsync();
        Assert.Equal(TestData.PastDate, permission.DeletedAt);
    }

    [Fact]
    public async Task Handle_PermissionsAssignedToProfiles_RemovesOnlyThoseRelations()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var otherModule = await _database.AddModuleAsync("Usuarios");
        var current = await _database.AddPermissionAsync(module.Id, "equipment.list");
        var alreadyDeleted = await _database.AddPermissionAsync(
            module.Id, "equipment.read", deletedAt: TestData.PastDate);
        var other = await _database.AddPermissionAsync(otherModule.Id, "users.list");
        await _database.AddProfileAsync("Administrador", current.Id, alreadyDeleted.Id, other.Id);

        await DeleteAsync(module.Id);

        await using var context = _database.CreateContext();
        var relation = await context.ProfilePermission.SingleAsync();
        Assert.Equal(other.Id, relation.PermissionId);
        var untouched = await context.Permission.SingleAsync(p => p.Id == other.Id);
        Assert.Null(untouched.DeletedAt);
        var untouchedModule = await context.Module.SingleAsync(m => m.Id == otherModule.Id);
        Assert.Null(untouchedModule.DeletedAt);
    }

    [Fact]
    public async Task Handle_ProfileLosesAllPermissions_ProfileRemains()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list");
        await _database.AddProfileAsync("Consulta", permission.Id);

        await DeleteAsync(module.Id);

        await using var context = _database.CreateContext();
        var profile = await context.Profile.SingleAsync();
        Assert.Null(profile.DeletedAt);
        Assert.Empty(await context.ProfilePermission.ToListAsync());
    }

    [Fact]
    public async Task Handle_ModuleWithASystemPermission_ThrowsConflictAndChangesNothing()
    {
        var module = await _database.AddModuleAsync("Permisos");
        var system = await _database.AddPermissionAsync(module.Id, "permissions.list", isSystem: true);
        await _database.AddPermissionAsync(module.Id, "permissions.read");
        await _database.AddProfileAsync("Administrador", system.Id);

        await Assert.ThrowsAsync<ConflictException>(() => DeleteAsync(module.Id));

        await using var context = _database.CreateContext();
        Assert.Null((await context.Module.SingleAsync()).DeletedAt);
        Assert.All(await context.Permission.ToListAsync(), p => Assert.Null(p.DeletedAt));
        Assert.Single(await context.ProfilePermission.ToListAsync());
    }

    [Fact]
    public async Task Handle_ModuleWithOnlyADeletedSystemPermission_IsDeleted()
    {
        var module = await _database.AddModuleAsync("Permisos");
        await _database.AddPermissionAsync(
            module.Id, "permissions.list", isSystem: true, deletedAt: TestData.PastDate);

        await DeleteAsync(module.Id);

        await using var context = _database.CreateContext();
        Assert.NotNull((await context.Module.SingleAsync()).DeletedAt);
    }

    [Fact]
    public async Task Handle_UnknownModule_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => DeleteAsync(999));
    }

    [Fact]
    public async Task Handle_DeletedModule_ThrowsNotFound()
    {
        var module = await _database.AddModuleAsync("Equipos", deletedAt: TestData.PastDate);

        await Assert.ThrowsAsync<NotFoundException>(() => DeleteAsync(module.Id));
    }
}
