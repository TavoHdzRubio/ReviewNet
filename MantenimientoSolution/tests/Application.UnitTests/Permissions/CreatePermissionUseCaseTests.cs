using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Permissions.DTOs;
using Mantenimiento.Application.Permissions.UseCases;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Application.UnitTests.Permissions;

public sealed class CreatePermissionUseCaseTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    private async Task<PermissionResponse> CreateAsync(CreatePermissionCommand command)
    {
        await using var context = _database.CreateContext();
        var useCase = new CreatePermissionUseCase(context, NullLogger<CreatePermissionUseCase>.Instance);
        return await useCase.Handle(command, CancellationToken.None);
    }

    private static CreatePermissionCommand Command(
        int moduleId, string name = "Listar", string key = "equipment.list",
        string route = "/api/equipment", int methodId = TestData.Get) => new()
    {
        ModuleId = moduleId,
        Name = name,
        Key = key,
        Route = route,
        MethodId = methodId
    };

    [Fact]
    public async Task Handle_ValidData_CreatesPermissionWithModuleAndMethodNames()
    {
        var module = await _database.AddModuleAsync("Equipos");

        var response = await CreateAsync(Command(module.Id));

        Assert.True(response.Id > 0);
        Assert.Equal("Equipos", response.ModuleName);
        Assert.Equal("GET", response.MethodName);
        Assert.Equal(0, response.ProfileCount);
        Assert.True(response.Active);
        Assert.False(response.IsSystem);
        await using var context = _database.CreateContext();
        var saved = await context.Permission.SingleAsync();
        Assert.Equal("equipment.list", saved.Key);
        Assert.Equal(string.Empty, saved.Description);
    }

    [Fact]
    public async Task Handle_TextsWithSpaces_AreTrimmed()
    {
        var module = await _database.AddModuleAsync("Equipos");

        await CreateAsync(Command(module.Id, name: "  Listar  ", key: " equipment.list ", route: " /api/equipment "));

        await using var context = _database.CreateContext();
        var saved = await context.Permission.SingleAsync();
        Assert.Equal("Listar", saved.Name);
        Assert.Equal("equipment.list", saved.Key);
        Assert.Equal("/api/equipment", saved.Route);
    }

    [Fact]
    public async Task Handle_InactivePermission_IsCreatedInactive()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var command = Command(module.Id);
        command.Active = false;

        var response = await CreateAsync(command);

        Assert.False(response.Active);
    }

    [Fact]
    public async Task Handle_SameNameInAnotherModule_IsAllowed()
    {
        var first = await _database.AddModuleAsync("Equipos");
        var second = await _database.AddModuleAsync("Usuarios");
        await _database.AddPermissionAsync(first.Id, "equipment.list", name: "Listar");

        var response = await CreateAsync(Command(second.Id, key: "users.list", route: "/api/users"));

        Assert.Equal("Usuarios", response.ModuleName);
    }

    [Fact]
    public async Task Handle_NameInUseInTheSameModule_ThrowsConflict()
    {
        var module = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(module.Id, "equipment.list", name: "Listar");

        await Assert.ThrowsAsync<ConflictException>(
            () => CreateAsync(Command(module.Id, key: "equipment.other", route: "/api/other")));
    }

    [Fact]
    public async Task Handle_NameOfInactivePermission_ThrowsConflict()
    {
        var module = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(module.Id, "equipment.list", active: false, name: "Listar");

        await Assert.ThrowsAsync<ConflictException>(
            () => CreateAsync(Command(module.Id, key: "equipment.other", route: "/api/other")));
    }

    [Fact]
    public async Task Handle_NameKeyAndRouteOfDeletedPermission_CanBeReused()
    {
        var module = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(
            module.Id, "equipment.list", deletedAt: TestData.PastDate, name: "Listar", route: "/api/equipment");

        var response = await CreateAsync(Command(module.Id));

        Assert.True(response.Id > 0);
    }

    [Fact]
    public async Task Handle_KeyInUse_ThrowsConflict()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var other = await _database.AddModuleAsync("Usuarios");
        await _database.AddPermissionAsync(other.Id, "equipment.list");

        await Assert.ThrowsAsync<ConflictException>(
            () => CreateAsync(Command(module.Id, name: "Otro", route: "/api/other")));
    }

    [Fact]
    public async Task Handle_KeyOfInactivePermission_ThrowsConflict()
    {
        var module = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(module.Id, "equipment.list", active: false);

        await Assert.ThrowsAsync<ConflictException>(
            () => CreateAsync(Command(module.Id, name: "Otro", route: "/api/other")));
    }

    [Fact]
    public async Task Handle_SameMethodAndRoute_ThrowsConflict()
    {
        var module = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(module.Id, "equipment.list", route: "/api/equipment");

        await Assert.ThrowsAsync<ConflictException>(
            () => CreateAsync(Command(module.Id, name: "Otro", key: "equipment.other", route: "/api/equipment")));
    }

    [Fact]
    public async Task Handle_MethodAndRouteOfInactivePermission_ThrowsConflict()
    {
        var module = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(module.Id, "equipment.list", active: false, route: "/api/equipment");

        await Assert.ThrowsAsync<ConflictException>(
            () => CreateAsync(Command(module.Id, name: "Otro", key: "equipment.other", route: "/api/equipment")));
    }

    [Fact]
    public async Task Handle_SameRouteWithAnotherMethod_IsAllowed()
    {
        var module = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(module.Id, "equipment.list", route: "/api/equipment");

        var response = await CreateAsync(Command(
            module.Id, name: "Crear", key: "equipment.create", route: "/api/equipment", methodId: TestData.Post));

        Assert.Equal("POST", response.MethodName);
    }

    [Fact]
    public async Task Handle_UnknownModule_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => CreateAsync(Command(999)));
    }

    [Fact]
    public async Task Handle_DeletedModule_ThrowsNotFound()
    {
        var module = await _database.AddModuleAsync("Equipos", deletedAt: TestData.PastDate);

        await Assert.ThrowsAsync<NotFoundException>(() => CreateAsync(Command(module.Id)));
    }

    [Fact]
    public async Task Handle_InactiveModule_ThrowsInvalidOperation()
    {
        var module = await _database.AddModuleAsync("Equipos", active: false);

        await Assert.ThrowsAsync<InvalidOperationException>(() => CreateAsync(Command(module.Id)));
    }

    [Fact]
    public async Task Handle_UnknownMethod_ThrowsNotFound()
    {
        var module = await _database.AddModuleAsync("Equipos");

        await Assert.ThrowsAsync<NotFoundException>(() => CreateAsync(Command(module.Id, methodId: 999)));
    }
}
