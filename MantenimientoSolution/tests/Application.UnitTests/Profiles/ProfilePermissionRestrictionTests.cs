using Mantenimiento.Application.Profiles.DTOs;
using Mantenimiento.Application.Profiles.UseCases;
using Mantenimiento.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Application.UnitTests.Profiles;

public sealed class ProfilePermissionRestrictionTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    private async Task<Permission> AddPermissionAsync(bool active = true, DateTime? deletedAt = null)
    {
        var module = await _database.AddModuleAsync($"Módulo {Guid.NewGuid()}");
        return await _database.AddPermissionAsync(module.Id, $"key.{module.Id}", active, deletedAt);
    }

    private async Task CreateAsync(params int[] permissionIds)
    {
        await using var context = _database.CreateContext();
        var useCase = new CreateProfileUseCase(context, NullLogger<CreateProfileUseCase>.Instance);
        await useCase.Handle(
            new CreateProfileCommand("Consulta", "", true, permissionIds), CancellationToken.None);
    }

    private async Task UpdateAsync(int profileId, params int[] permissionIds)
    {
        await using var context = _database.CreateContext();
        var useCase = new UpdateProfileUseCase(context, NullLogger<UpdateProfileUseCase>.Instance);
        var command = new UpdateProfileCommand { Id = profileId, Name = "Consulta", PermissionIds = permissionIds };
        await useCase.Handle(command, CancellationToken.None);
    }

    [Fact]
    public async Task Create_DeletedPermission_IsRejected()
    {
        var deleted = await AddPermissionAsync(deletedAt: TestData.PastDate);

        await Assert.ThrowsAsync<InvalidOperationException>(() => CreateAsync(deleted.Id));

        await using var context = _database.CreateContext();
        Assert.Empty(await context.Profile.ToListAsync());
    }

    [Fact]
    public async Task Create_UnknownPermission_IsRejected()
    {
        var permission = await AddPermissionAsync();

        await Assert.ThrowsAsync<InvalidOperationException>(() => CreateAsync(permission.Id, 999));
    }

    [Fact]
    public async Task Create_NotDeletedPermissions_AreAssigned()
    {
        var active = await AddPermissionAsync();
        var inactive = await AddPermissionAsync(active: false);

        await CreateAsync(active.Id, inactive.Id, active.Id);

        await using var context = _database.CreateContext();
        Assert.Equal(2, await context.ProfilePermission.CountAsync());
    }

    [Fact]
    public async Task Update_DeletedPermission_IsRejected()
    {
        var current = await AddPermissionAsync();
        var deleted = await AddPermissionAsync(deletedAt: TestData.PastDate);
        var profile = await _database.AddProfileAsync("Consulta", current.Id);

        await Assert.ThrowsAsync<InvalidOperationException>(() => UpdateAsync(profile.Id, deleted.Id));

        await using var context = _database.CreateContext();
        var relation = await context.ProfilePermission.SingleAsync();
        Assert.Equal(current.Id, relation.PermissionId);
    }

    [Fact]
    public async Task Update_NotDeletedPermission_IsAssigned()
    {
        var current = await AddPermissionAsync();
        var replacement = await AddPermissionAsync();
        var profile = await _database.AddProfileAsync("Consulta", current.Id);

        await UpdateAsync(profile.Id, replacement.Id);

        await using var context = _database.CreateContext();
        var relation = await context.ProfilePermission.SingleAsync();
        Assert.Equal(replacement.Id, relation.PermissionId);
    }
}
