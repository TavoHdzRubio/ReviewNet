using Mantenimiento.Application.Common.Exceptions;
using Mantenimiento.Application.Common.Models;
using Mantenimiento.Application.Modules.DTOs;
using Mantenimiento.Application.Modules.UseCases;

namespace Application.UnitTests.Modules;

public sealed class GetModuleUseCasesTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    private async Task<ModuleResponse> GetByIdAsync(int id)
    {
        await using var context = _database.CreateContext();
        var useCase = new GetModuleByIdUseCase(context);
        return await useCase.Handle(new GetModuleByIdQuery(id), CancellationToken.None);
    }

    private async Task<PagedResponse<ModuleResponse>> ListAsync(
        string? name = null, int? pageNumber = null, int? pageSize = null, bool? active = null)
    {
        await using var context = _database.CreateContext();
        var useCase = new GetModulesUseCase(context);
        var query = new GetModulesQuery { Name = name, Active = active, PageNumber = pageNumber, PageSize = pageSize };
        return await useCase.Handle(query, CancellationToken.None);
    }

    [Fact]
    public async Task GetById_ExistingModule_CountsOnlyNotDeletedPermissions()
    {
        var module = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(module.Id, "equipment.list");
        await _database.AddPermissionAsync(module.Id, "equipment.read", active: false);
        await _database.AddPermissionAsync(module.Id, "equipment.delete", deletedAt: TestData.PastDate);

        var response = await GetByIdAsync(module.Id);

        Assert.Equal("Equipos", response.Name);
        Assert.Equal(2, response.PermissionCount);
    }

    [Fact]
    public async Task GetById_DeletedModule_ThrowsNotFound()
    {
        var module = await _database.AddModuleAsync("Equipos", deletedAt: TestData.PastDate);

        await Assert.ThrowsAsync<NotFoundException>(() => GetByIdAsync(module.Id));
    }

    [Fact]
    public async Task GetById_UnknownModule_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => GetByIdAsync(999));
    }

    [Fact]
    public async Task List_WithoutParameters_ExcludesDeletedAndOrdersByName()
    {
        await _database.AddModuleAsync("Usuarios");
        await _database.AddModuleAsync("Equipos");
        await _database.AddModuleAsync("Perfiles", deletedAt: TestData.PastDate);

        var response = await ListAsync();

        Assert.Equal(["Equipos", "Usuarios"], response.Items.Select(m => m.Name));
        Assert.Equal(2, response.TotalCount);
    }

    [Fact]
    public async Task List_ByPartialName_ReturnsMatches()
    {
        await _database.AddModuleAsync("Equipos");
        await _database.AddModuleAsync("Usuarios");

        var response = await ListAsync(name: "uar");

        Assert.Equal("Usuarios", Assert.Single(response.Items).Name);
        Assert.Equal(1, response.TotalCount);
    }

    [Theory]
    [InlineData(true, "Equipos")]
    [InlineData(false, "Usuarios")]
    public async Task List_ByActive_ReturnsOnlyThatValue(bool active, string expectedName)
    {
        await _database.AddModuleAsync("Equipos", active: true);
        await _database.AddModuleAsync("Usuarios", active: false);

        var response = await ListAsync(active: active);

        Assert.Equal(expectedName, Assert.Single(response.Items).Name);
        Assert.Equal(1, response.TotalCount);
    }

    [Fact]
    public async Task List_WithoutActive_ReturnsActiveAndInactive()
    {
        await _database.AddModuleAsync("Equipos", active: true);
        await _database.AddModuleAsync("Usuarios", active: false);

        var response = await ListAsync();

        Assert.Equal(["Equipos", "Usuarios"], response.Items.Select(m => m.Name));
    }

    [Fact]
    public async Task List_ByActive_DoesNotReturnDeletedModules()
    {
        await _database.AddModuleAsync("Equipos", active: false);
        await _database.AddModuleAsync("Perfiles", active: false, deletedAt: TestData.PastDate);

        var response = await ListAsync(active: false);

        Assert.Equal("Equipos", Assert.Single(response.Items).Name);
    }

    [Fact]
    public async Task List_ByActiveAndName_CombinesBothFilters()
    {
        await _database.AddModuleAsync("Equipos", active: true);
        await _database.AddModuleAsync("Equipos viejos", active: false);
        await _database.AddModuleAsync("Usuarios", active: false);

        var response = await ListAsync(name: "Equipos", active: false);

        Assert.Equal("Equipos viejos", Assert.Single(response.Items).Name);
        Assert.Equal(1, response.TotalCount);
    }

    [Fact]
    public async Task List_ByActive_TotalCountIgnoresPagination()
    {
        for (var i = 1; i <= 3; i++)
        {
            await _database.AddModuleAsync($"Inactivo {i}", active: false);
        }
        await _database.AddModuleAsync("Activo", active: true);

        var response = await ListAsync(active: false, pageNumber: 2, pageSize: 2);

        Assert.Equal("Inactivo 3", Assert.Single(response.Items).Name);
        Assert.Equal(3, response.TotalCount);
    }

    [Fact]
    public async Task List_WithoutPageSize_ReturnsTenItems()
    {
        for (var i = 1; i <= 11; i++)
        {
            await _database.AddModuleAsync($"Módulo {i:00}");
        }

        var response = await ListAsync();

        Assert.Equal(10, response.Items.Count);
        Assert.Equal(11, response.TotalCount);
    }

    [Fact]
    public async Task List_SecondPage_ReturnsThatPageAndTotal()
    {
        await _database.AddModuleAsync("C");
        await _database.AddModuleAsync("A");
        await _database.AddModuleAsync("B");

        var response = await ListAsync(pageNumber: 2, pageSize: 2);

        Assert.Equal("C", Assert.Single(response.Items).Name);
        Assert.Equal(3, response.TotalCount);
    }

    [Fact]
    public async Task List_PageBeyondEnd_ReturnsEmptyWithTotal()
    {
        await _database.AddModuleAsync("Equipos");

        var response = await ListAsync(pageNumber: 5);

        Assert.Empty(response.Items);
        Assert.Equal(1, response.TotalCount);
    }
}
