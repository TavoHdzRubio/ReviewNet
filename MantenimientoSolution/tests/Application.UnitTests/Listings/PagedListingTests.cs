using Mantenimiento.Application.Equipment.DTOs;
using Mantenimiento.Application.MaintenanceOrderStatuses.DTOs;
using Mantenimiento.Application.MaintenanceOrderStatuses.UseCases;
using Mantenimiento.Application.Profiles.DTOs;
using Mantenimiento.Application.Profiles.UseCases;
using Mantenimiento.Application.Users.DTOs;
using Mantenimiento.Application.Users.UseCases;
using Mantenimiento.Domain.Entities;
using GetEquipmentsUseCase = Mantenimiento.Application.Equipment.UseCases.GetEquipmentsUseCase;

namespace Application.UnitTests.Listings;

// Cada listado existente debe devolver la página pedida y el total sin paginar.
public sealed class PagedListingTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    [Fact]
    public async Task Equipment_ReturnsPageAndTotal()
    {
        await _database.AddAsync(new Equipment { Code = "2", Name = "Torno" });
        await _database.AddAsync(new Equipment { Code = "1", Name = "Sierra" });
        await _database.AddAsync(new Equipment { Code = "3", Name = "Prensa", DeletedAt = TestData.PastDate });
        await using var context = _database.CreateContext();
        var request = new GetEquipmentsRequest(null, null, null, null, 1, 1);

        var response = await new GetEquipmentsUseCase(context).Handle(request, CancellationToken.None);

        Assert.Equal("Sierra", Assert.Single(response.Items).Name);
        Assert.Equal(2, response.TotalCount);
    }

    [Fact]
    public async Task Users_ReturnsPageAndTotal()
    {
        await _database.AddAsync(new User { Name = "Beto", LastName = "B", Email = "b@x.com", Password = "x" });
        await _database.AddAsync(new User { Name = "Ana", LastName = "A", Email = "a@x.com", Password = "x" });
        await using var context = _database.CreateContext();
        var request = new GetUsersQuery { PageSize = 1 };

        var response = await new GetUsersUseCase(context).Handle(request, CancellationToken.None);

        Assert.Equal("Ana", Assert.Single(response.Items).Name);
        Assert.Equal(2, response.TotalCount);
    }

    [Fact]
    public async Task Profiles_ReturnsPageAndTotal()
    {
        await _database.AddProfileAsync("Técnico");
        await _database.AddProfileAsync("Administrador");
        await using var context = _database.CreateContext();
        var request = new GetProfilesQuery { PageNumber = 2, PageSize = 1 };

        var response = await new GetProfilesUseCase(context).Handle(request, CancellationToken.None);

        Assert.Equal("Técnico", Assert.Single(response.Items).Name);
        Assert.Equal(2, response.TotalCount);
    }

    [Fact]
    public async Task MaintenanceOrderStatuses_OrdersBeforePaginating()
    {
        // Los tres estados vienen de los datos semilla: Pendiente, En Proceso y Completada.
        await using var context = _database.CreateContext();
        var request = new GetMaintenanceOrderStatusRequest(null, 1, 1);

        var response = await new GetMaintenanceOrderStatusUseCase(context).Handle(request, CancellationToken.None);

        Assert.Equal("Completada", Assert.Single(response.Items).Name);
        Assert.Equal(3, response.TotalCount);
    }
}
