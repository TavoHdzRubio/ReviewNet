using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Common.Models;
using Mantenimiento.Application.Permissions.DTOs;
using Mantenimiento.Application.Permissions.UseCases;

namespace Application.UnitTests.Permissions;

public sealed class GetPermissionUseCasesTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    private async Task<PermissionResponse> GetByIdAsync(int id)
    {
        await using var context = _database.CreateContext();
        var useCase = new GetPermissionByIdUseCase(context);
        return await useCase.Handle(new GetPermissionByIdQuery(id), CancellationToken.None);
    }

    private async Task<PagedResponse<PermissionResponse>> ListAsync(
        string? name = null, int? moduleId = null, int? methodId = null, bool? active = null,
        int? pageNumber = null, int? pageSize = null)
    {
        await using var context = _database.CreateContext();
        var useCase = new GetPermissionsUseCase(context);
        var query = new GetPermissionsQuery
        {
            Name = name, ModuleId = moduleId, MethodId = methodId, Active = active,
            PageNumber = pageNumber, PageSize = pageSize
        };
        return await useCase.Handle(query, CancellationToken.None);
    }

    [Fact]
    public async Task GetById_ExistingPermission_ReturnsModuleMethodAndProfileCount()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var permission = await _database.AddPermissionAsync(
            module.Id, "equipment.create", isSystem: true, methodId: TestData.Post);
        await _database.AddProfileAsync("Administrador", permission.Id);
        await _database.AddProfileAsync("Consulta", permission.Id);

        var response = await GetByIdAsync(permission.Id);

        Assert.Equal("Equipos", response.ModuleName);
        Assert.Equal(module.Id, response.ModuleId);
        Assert.Equal("POST", response.MethodName);
        Assert.Equal(TestData.Post, response.MethodId);
        Assert.True(response.IsSystem);
        Assert.Equal(2, response.ProfileCount);
    }

    [Fact]
    public async Task GetById_DeletedPermission_ThrowsNotFound()
    {
        var module = await _database.AddModuleAsync("Equipos");
        var permission = await _database.AddPermissionAsync(module.Id, "equipment.list", deletedAt: TestData.PastDate);

        await Assert.ThrowsAsync<NotFoundException>(() => GetByIdAsync(permission.Id));
    }

    [Fact]
    public async Task GetById_UnknownPermission_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => GetByIdAsync(999));
    }

    [Fact]
    public async Task List_WithoutParameters_ExcludesDeletedAndOrdersByModuleThenName()
    {
        var users = await _database.AddModuleAsync("Usuarios");
        var equipment = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(users.Id, "users.list", name: "Listar");
        await _database.AddPermissionAsync(equipment.Id, "equipment.read", name: "Consultar");
        await _database.AddPermissionAsync(equipment.Id, "equipment.create", name: "Crear");
        await _database.AddPermissionAsync(equipment.Id, "equipment.old", name: "Antiguo", deletedAt: TestData.PastDate);

        var response = await ListAsync();

        Assert.Equal(["Consultar", "Crear", "Listar"], response.Items.Select(p => p.Name));
        Assert.Equal(["Equipos", "Equipos", "Usuarios"], response.Items.Select(p => p.ModuleName));
        Assert.Equal(3, response.TotalCount);
    }

    [Fact]
    public async Task List_ByPartialName_ReturnsMatches()
    {
        var module = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(module.Id, "equipment.list", name: "Listar equipos");
        await _database.AddPermissionAsync(module.Id, "equipment.read", name: "Consultar");

        var response = await ListAsync(name: "star");

        Assert.Equal("Listar equipos", Assert.Single(response.Items).Name);
    }

    [Fact]
    public async Task List_ByModule_ReturnsOnlyThatModule()
    {
        var equipment = await _database.AddModuleAsync("Equipos");
        var users = await _database.AddModuleAsync("Usuarios");
        await _database.AddPermissionAsync(equipment.Id, "equipment.list");
        await _database.AddPermissionAsync(users.Id, "users.list");

        var response = await ListAsync(moduleId: users.Id);

        Assert.Equal("users.list", Assert.Single(response.Items).Key);
    }

    [Fact]
    public async Task List_ByUnknownModule_ReturnsAnEmptyPage()
    {
        var module = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(module.Id, "equipment.list");

        var response = await ListAsync(moduleId: 999);

        Assert.Empty(response.Items);
        Assert.Equal(0, response.TotalCount);
    }

    [Fact]
    public async Task List_ByMethod_ReturnsOnlyThatMethod()
    {
        var module = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(module.Id, "equipment.list");
        await _database.AddPermissionAsync(module.Id, "equipment.create", methodId: TestData.Post);

        var response = await ListAsync(methodId: TestData.Post);

        Assert.Equal("equipment.create", Assert.Single(response.Items).Key);
    }

    [Theory]
    [InlineData(true, "equipment.list")]
    [InlineData(false, "equipment.read")]
    public async Task List_ByActive_ReturnsOnlyThatValue(bool active, string expectedKey)
    {
        var module = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(module.Id, "equipment.list", active: true);
        await _database.AddPermissionAsync(module.Id, "equipment.read", active: false);

        var response = await ListAsync(active: active);

        Assert.Equal(expectedKey, Assert.Single(response.Items).Key);
    }

    [Fact]
    public async Task List_CombinedFilters_AreAppliedTogether()
    {
        var equipment = await _database.AddModuleAsync("Equipos");
        var users = await _database.AddModuleAsync("Usuarios");
        await _database.AddPermissionAsync(equipment.Id, "equipment.list", name: "Listar", active: true);
        await _database.AddPermissionAsync(equipment.Id, "equipment.read", name: "Listar uno", active: false);
        await _database.AddPermissionAsync(users.Id, "users.list", name: "Listar", active: true);

        var response = await ListAsync(name: "list", moduleId: equipment.Id, active: true);

        Assert.Equal("equipment.list", Assert.Single(response.Items).Key);
        Assert.Equal(1, response.TotalCount);
    }

    [Fact]
    public async Task List_Paged_ReturnsThePageAndTheTotal()
    {
        var module = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(module.Id, "equipment.a", name: "A");
        await _database.AddPermissionAsync(module.Id, "equipment.b", name: "B");
        await _database.AddPermissionAsync(module.Id, "equipment.c", name: "C");

        var response = await ListAsync(pageNumber: 2, pageSize: 2);

        Assert.Equal("C", Assert.Single(response.Items).Name);
        Assert.Equal(3, response.TotalCount);
    }

    [Fact]
    public async Task List_PageBeyondTheLast_ReturnsNoItemsAndTheTotal()
    {
        var module = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(module.Id, "equipment.a", name: "A");

        var response = await ListAsync(pageNumber: 5, pageSize: 10);

        Assert.Empty(response.Items);
        Assert.Equal(1, response.TotalCount);
    }
}
