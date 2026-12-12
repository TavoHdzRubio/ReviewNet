using Microsoft.EntityFrameworkCore;

namespace Application.UnitTests.Permissions;

// Comprueban el modelo (no las consultas): corren aunque las consultas LINQ aún no estén escritas.
public sealed class PermissionSchemaTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task RequestMethods_AreSeeded()
    {
        await using var context = _database.CreateContext();

        var names = await context.RequestMethod.OrderBy(m => m.Id).Select(m => m.Name).ToListAsync();

        Assert.Equal(["GET", "POST", "PUT", "PATCH", "DELETE"], names);
    }

    [Fact]
    public async Task Permission_IsPersistedWithMethodAndDefaults()
    {
        var module = await _database.AddModuleAsync("Equipos");
        await _database.AddPermissionAsync(module.Id, "equipment.create", methodId: TestData.Post);

        await using var context = _database.CreateContext();
        var permission = await context.Permission.Include(p => p.Method).SingleAsync();
        Assert.Equal("POST", permission.Method.Name);
        Assert.False(permission.IsSystem);
        Assert.Null(permission.CreatedBy);
        Assert.Null(permission.UpdatedBy);
        Assert.Null(permission.DeletedBy);
    }

    [Fact]
    public async Task Permission_SameNameInDifferentModules_IsAllowed()
    {
        var first = await _database.AddModuleAsync("Equipos");
        var second = await _database.AddModuleAsync("Usuarios");
        await _database.AddPermissionAsync(first.Id, "equipment.list", name: "Listar");
        await _database.AddPermissionAsync(second.Id, "users.list", name: "Listar");

        await using var context = _database.CreateContext();
        Assert.Equal(2, await context.Permission.CountAsync());
    }
}
