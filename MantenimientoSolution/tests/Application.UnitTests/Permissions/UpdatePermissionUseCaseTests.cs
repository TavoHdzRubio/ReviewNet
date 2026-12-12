using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Permissions.DTOs;
using Mantenimiento.Application.Permissions.UseCases;
using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Application.UnitTests.Permissions;

public sealed class UpdatePermissionUseCaseTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    private async Task<PermissionResponse> UpdateAsync(UpdatePermissionCommand command)
    {
        await using var context = _database.CreateContext();
        var useCase = new UpdatePermissionUseCase(context, NullLogger<UpdatePermissionUseCase>.Instance);
        return await useCase.Handle(command, CancellationToken.None);
    }

    // Reenvía los valores actuales del permiso, salvo los que se indiquen.
    private static UpdatePermissionCommand CommandFor(
        Permission permission,
        string? name = null, string? key = null, string? route = null,
        int? methodId = null, int? moduleId = null, bool active = true) => new()
    {
        Id = permission.Id,
        Name = name ?? permission.Name,
        Description = "Nueva",
        Key = key ?? permission.Key,
        Route = route ?? permission.Route,
        MethodId = methodId ?? permission.MethodId,
        ModuleId = moduleId ?? permission.ModuleId,
        Active = active
    };

    [Fact]
    public async Task Handle_ValidData_UpdatesPermission()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list");

        var response = await UpdateAsync(CommandFor(
            permission, name: "Nuevo", key: "equipment.all", route: "/api/all",
            methodId: TestData.Post, active: false));

        Assert.Equal("Nuevo", response.Name);
        Assert.Equal("POST", response.MethodName);
        await using var context = _database.CreateContext();
        var saved = await context.Permission.SingleAsync();
        Assert.Equal("equipment.all", saved.Key);
        Assert.Equal("/api/all", saved.Route);
        Assert.Equal("Nueva", saved.Description);
        Assert.False(saved.Active);
        Assert.NotNull(saved.UpdatedAt);
    }

    [Fact]
    public async Task Handle_OwnNameKeyAndRoute_AreAllowed()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list");

        var response = await UpdateAsync(CommandFor(permission));

        Assert.Equal("equipment.list", response.Key);
    }

    [Fact]
    public async Task Handle_UnknownPermission_ThrowsNotFound()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list");
        var command = CommandFor(permission);
        command.Id = 999;

        await Assert.ThrowsAsync<NotFoundException>(() => UpdateAsync(command));
    }

    [Fact]
    public async Task Handle_DeletedPermission_ThrowsNotFound()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list", deletedAt: TestData.PastDate);

        await Assert.ThrowsAsync<NotFoundException>(() => UpdateAsync(CommandFor(permission)));
    }

    [Fact]
    public async Task Handle_NameOfAnotherPermissionInTheModule_ThrowsConflict()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list", name: "Listar");
        await _database.AddPermissionAsync(module.Id, "equipment.read", name: "Consultar");

        await Assert.ThrowsAsync<ConflictException>(() => UpdateAsync(CommandFor(permission, name: "Consultar")));
    }

    [Fact]
    public async Task Handle_KeyOfAnotherPermission_ThrowsConflict()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list");
        await _database.AddPermissionAsync(module.Id, "equipment.read");

        await Assert.ThrowsAsync<ConflictException>(() => UpdateAsync(CommandFor(permission, key: "equipment.read")));
    }

    [Fact]
    public async Task Handle_MethodAndRouteOfAnotherPermission_ThrowsConflict()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list", route: "/api/a");
        await _database.AddPermissionAsync(module.Id, "equipment.read", route: "/api/b");

        await Assert.ThrowsAsync<ConflictException>(() => UpdateAsync(CommandFor(permission, route: "/api/b")));
    }

    [Fact]
    public async Task Handle_RouteOfAnotherPermissionWithAnotherMethod_IsAllowed()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list", route: "/api/a");
        await _database.AddPermissionAsync(module.Id, "equipment.read", route: "/api/b", methodId: TestData.Post);

        var response = await UpdateAsync(CommandFor(permission, route: "/api/b"));

        Assert.Equal("/api/b", response.Route);
    }

    [Fact]
    public async Task Handle_MoveToAnotherModule_ChangesTheModule()
    {
        var first = await _database.AddModuleAsync("Equipos");
        var second = await _database.AddModuleAsync("Usuarios");
        var permission = await _database.AddPermissionAsync(first.Id, "equipment.list", name: "Listar");

        var response = await UpdateAsync(CommandFor(permission, moduleId: second.Id));

        Assert.Equal(second.Id, response.ModuleId);
        Assert.Equal("Usuarios", response.ModuleName);
    }

    [Fact]
    public async Task Handle_MoveToModuleWhereTheNameIsTaken_ThrowsConflict()
    {
        var first = await _database.AddModuleAsync("Equipos");
        var second = await _database.AddModuleAsync("Usuarios");
        var permission = await _database.AddPermissionAsync(first.Id, "equipment.list", name: "Listar");
        await _database.AddPermissionAsync(second.Id, "users.list", name: "Listar");

        await Assert.ThrowsAsync<ConflictException>(() => UpdateAsync(CommandFor(permission, moduleId: second.Id)));
    }

    [Fact]
    public async Task Handle_MoveToUnknownModule_ThrowsNotFound()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list");

        await Assert.ThrowsAsync<NotFoundException>(() => UpdateAsync(CommandFor(permission, moduleId: 999)));
    }

    [Fact]
    public async Task Handle_MoveToDeletedModule_ThrowsNotFound()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var deleted = await _database.AddModuleAsync("Usuarios", deletedAt: TestData.PastDate);
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list");

        await Assert.ThrowsAsync<NotFoundException>(() => UpdateAsync(CommandFor(permission, moduleId: deleted.Id)));
    }

    [Fact]
    public async Task Handle_MoveToInactiveModule_ThrowsInvalidOperation()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var inactive = await _database.AddModuleAsync("Usuarios", active: false);
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list");

        await Assert.ThrowsAsync<InvalidOperationException>(() => UpdateAsync(CommandFor(permission, moduleId: inactive.Id)));
    }

    [Fact]
    public async Task Handle_EditInsideAnInactiveModule_IsAllowed()
    {
        var module = await _database.AddModuleAsync("Equipos", active: false);
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list");

        var response = await UpdateAsync(CommandFor(permission, name: "Nuevo"));

        Assert.Equal("Nuevo", response.Name);
    }

    [Fact]
    public async Task Handle_UnknownMethod_ThrowsNotFound()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list");

        await Assert.ThrowsAsync<NotFoundException>(() => UpdateAsync(CommandFor(permission, methodId: 999)));
    }

    [Fact]
    public async Task Handle_DeactivatingAPermission_KeepsItsProfileAssignments()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list");
        await _database.AddProfileAsync("Consulta", permission.Id);

        await UpdateAsync(CommandFor(permission, active: false));

        await using var context = _database.CreateContext();
        Assert.Single(await context.ProfilePermission.ToListAsync());
    }
}
