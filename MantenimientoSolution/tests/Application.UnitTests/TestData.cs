using Mantenimiento.Domain.Entities;

namespace Application.UnitTests;

internal static class TestData
{
    public static readonly DateTime PastDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static async Task<Module> AddModuleAsync(
        this TestDatabase database, string name, bool active = true, DateTime? deletedAt = null)
    {
        var module = new Module { Name = name, Active = active, DeletedAt = deletedAt };
        return await database.AddAsync(module);
    }

    // Ids del catálogo de métodos, sembrado por EnsureCreated.
    public const int Get = 1;
    public const int Post = 2;

    public static async Task<Permission> AddPermissionAsync(
        this TestDatabase database, int moduleId, string key, bool active = true, DateTime? deletedAt = null,
        bool isSystem = false, string? name = null, string? route = null, int methodId = Get)
    {
        var permission = new Permission
        {
            ModuleId = moduleId,
            Name = name ?? key,
            Key = key,
            Route = route ?? $"/api/{key}",
            MethodId = methodId,
            Active = active,
            IsSystem = isSystem,
            DeletedAt = deletedAt
        };
        return await database.AddAsync(permission);
    }

    public static async Task<Profile> AddProfileAsync(
        this TestDatabase database, string name, params int[] permissionIds)
    {
        var profile = new Profile { Name = name };
        foreach (var permissionId in permissionIds)
        {
            profile.ProfilePermissions.Add(new ProfilePermission { PermissionId = permissionId });
        }
        return await database.AddAsync(profile);
    }

    public static async Task<T> AddAsync<T>(this TestDatabase database, T entity) where T : class
    {
        await using var context = database.CreateContext();
        context.Add(entity);
        await context.SaveChangesAsync();
        return entity;
    }
}
