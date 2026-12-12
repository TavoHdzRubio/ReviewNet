using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Permissions.DTOs;
using Mantenimiento.Application.Permissions.UseCases;
using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Application.UnitTests.Permissions;

// Un permiso del sistema solo admite cambios de nombre y descripción, y no se desactiva ni se borra.
public sealed class SystemPermissionTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    private Task<Permission> AddSystemPermissionAsync(int moduleId) =>
        _database.AddPermissionAsync(
            moduleId, "permissions.list", isSystem: true, name: "Listar", route: "/api/permissions");

    private async Task<PermissionResponse> UpdateAsync(UpdatePermissionCommand command)
    {
        await using var context = _database.CreateContext();
        var useCase = new UpdatePermissionUseCase(context, NullLogger<UpdatePermissionUseCase>.Instance);
        return await useCase.Handle(command, CancellationToken.None);
    }

    private static UpdatePermissionCommand SameValues(Permission permission) => new()
    {
        Id = permission.Id,
        Name = permission.Name,
        Description = permission.Description,
        Key = permission.Key,
        Route = permission.Route,
        MethodId = permission.MethodId,
        ModuleId = permission.ModuleId,
        Active = true
    };

    [Fact]
    public async Task Update_NameAndDescription_AreAllowed()
    {
        var module = await _database.AddModuleAsync("Permisos");
        var permission = await AddSystemPermissionAsync(module.Id);
        var command = SameValues(permission);
        command.Name = "Consultar todos";
        command.Description = "Nueva descripción";

        var response = await UpdateAsync(command);

        Assert.Equal("Consultar todos", response.Name);
        Assert.True(response.IsSystem);
    }

    [Fact]
    public async Task Update_ResendingTheSameProtectedValues_IsAllowed()
    {
        var module = await _database.AddModuleAsync("Permisos");
        var permission = await AddSystemPermissionAsync(module.Id);

        var response = await UpdateAsync(SameValues(permission));

        Assert.Equal("permissions.list", response.Key);
    }

    [Fact]
    public async Task Update_ChangingTheKey_ThrowsConflict()
    {
        var module = await _database.AddModuleAsync("Permisos");
        var permission = await AddSystemPermissionAsync(module.Id);
        var command = SameValues(permission);
        command.Key = "permissions.all";

        await Assert.ThrowsAsync<ConflictException>(() => UpdateAsync(command));
    }

    [Fact]
    public async Task Update_ChangingTheRoute_ThrowsConflict()
    {
        var module = await _database.AddModuleAsync("Permisos");
        var permission = await AddSystemPermissionAsync(module.Id);
        var command = SameValues(permission);
        command.Route = "/api/other";

        await Assert.ThrowsAsync<ConflictException>(() => UpdateAsync(command));
    }

    [Fact]
    public async Task Update_ChangingTheMethod_ThrowsConflict()
    {
        var module = await _database.AddModuleAsync("Permisos");
        var permission = await AddSystemPermissionAsync(module.Id);
        var command = SameValues(permission);
        command.MethodId = TestData.Post;

        await Assert.ThrowsAsync<ConflictException>(() => UpdateAsync(command));
    }

    [Fact]
    public async Task Update_ChangingTheModule_ThrowsConflict()
    {
        var module = await _database.AddModuleAsync("Permisos");
        var other = await _database.AddModuleAsync("Usuarios");
        var permission = await AddSystemPermissionAsync(module.Id);
        var command = SameValues(permission);
        command.ModuleId = other.Id;

        await Assert.ThrowsAsync<ConflictException>(() => UpdateAsync(command));
    }

    [Fact]
    public async Task Update_Deactivating_ThrowsConflictAndKeepsItActive()
    {
        var module = await _database.AddModuleAsync("Permisos");
        var permission = await AddSystemPermissionAsync(module.Id);
        var command = SameValues(permission);
        command.Active = false;

        await Assert.ThrowsAsync<ConflictException>(() => UpdateAsync(command));

        await using var context = _database.CreateContext();
        Assert.True((await context.Permission.SingleAsync()).Active);
    }

    [Fact]
    public async Task Delete_ThrowsConflictAndKeepsItsProfileAssignments()
    {
        var module = await _database.AddModuleAsync("Permisos");
        var permission = await AddSystemPermissionAsync(module.Id);
        await _database.AddProfileAsync("Administrador", permission.Id);

        await using (var context = _database.CreateContext())
        {
            var useCase = new DeletePermissionUseCase(context, NullLogger<DeletePermissionUseCase>.Instance);
            await Assert.ThrowsAsync<ConflictException>(
                () => useCase.Handle(new DeletePermissionCommand(permission.Id), CancellationToken.None));
        }

        await using var check = _database.CreateContext();
        Assert.Null((await check.Permission.SingleAsync()).DeletedAt);
        Assert.Single(await check.ProfilePermission.ToListAsync());
    }

    [Fact]
    public async Task Create_NeverCreatesASystemPermission()
    {
        var module = await _database.AddModuleAsync("Permisos");
        await using var context = _database.CreateContext();
        var useCase = new CreatePermissionUseCase(context, NullLogger<CreatePermissionUseCase>.Instance);

        var response = await useCase.Handle(
            new CreatePermissionCommand
            {
                ModuleId = module.Id, Name = "Listar", Key = "permissions.list", Route = "/api/permissions", MethodId = 1
            },
            CancellationToken.None);

        Assert.False(response.IsSystem);
    }
}
