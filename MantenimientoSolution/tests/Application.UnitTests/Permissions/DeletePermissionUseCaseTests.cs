using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Permissions.DTOs;
using Mantenimiento.Application.Permissions.UseCases;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Application.UnitTests.Permissions;

public sealed class DeletePermissionUseCaseTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    private async Task DeleteAsync(int id)
    {
        await using var context = _database.CreateContext();
        var useCase = new DeletePermissionUseCase(context, NullLogger<DeletePermissionUseCase>.Instance);
        await useCase.Handle(new DeletePermissionCommand(id), CancellationToken.None);
    }

    [Fact]
    public async Task Handle_ExistingPermission_MarksItAsDeleted()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list");

        await DeleteAsync(permission.Id);

        await using var context = _database.CreateContext();
        var saved = await context.Permission.SingleAsync();
        Assert.NotNull(saved.DeletedAt);
    }

    [Fact]
    public async Task Handle_PermissionAssignedToProfiles_RemovesOnlyItsRelations()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var target = await _database.AddPermissionAsync(module.Id, "equipment.list");
        var other = await _database.AddPermissionAsync(module.Id, "equipment.read");
        await _database.AddProfileAsync("Administrador", target.Id, other.Id);
        await _database.AddProfileAsync("Consulta", target.Id);

        await DeleteAsync(target.Id);

        await using var context = _database.CreateContext();
        var relation = await context.ProfilePermission.SingleAsync();
        Assert.Equal(other.Id, relation.PermissionId);
        var untouched = await context.Permission.SingleAsync(p => p.Id == other.Id);
        Assert.Null(untouched.DeletedAt);
    }

    [Fact]
    public async Task Handle_ProfileLosesAllPermissions_ProfileRemains()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list");
        await _database.AddProfileAsync("Consulta", permission.Id);

        await DeleteAsync(permission.Id);

        await using var context = _database.CreateContext();
        var profile = await context.Profile.SingleAsync();
        Assert.Null(profile.DeletedAt);
    }

    [Fact]
    public async Task Handle_DoesNotTouchTheModule()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list");

        await DeleteAsync(permission.Id);

        await using var context = _database.CreateContext();
        Assert.Null((await context.Module.SingleAsync()).DeletedAt);
    }

    [Fact]
    public async Task Handle_UnknownPermission_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => DeleteAsync(999));
    }

    [Fact]
    public async Task Handle_AlreadyDeletedPermission_ThrowsNotFound()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list", deletedAt: TestData.PastDate);

        await Assert.ThrowsAsync<NotFoundException>(() => DeleteAsync(permission.Id));
    }
}
