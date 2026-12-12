using Mantenimiento.Application.RequestMethods.DTOs;
using Mantenimiento.Application.RequestMethods.UseCases;
using Mantenimiento.Application.RequestMethods.Validators;

namespace Application.UnitTests.RequestMethods;

public sealed class RequestMethodUseCaseTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public void Dispose() => _database.Dispose();

    private async Task<Mantenimiento.Application.Common.Models.PagedResponse<RequestMethodResponse>> ListAsync(
        string? name = null, int? pageNumber = null, int? pageSize = null)
    {
        await using var context = _database.CreateContext();
        var useCase = new GetRequestMethodsUseCase(context);
        var query = new GetRequestMethodsQuery { Name = name, PageNumber = pageNumber, PageSize = pageSize };
        return await useCase.Handle(query, CancellationToken.None);
    }

    [Fact]
    public async Task List_WithoutParameters_ReturnsAllOrderedByName()
    {
        var response = await ListAsync();

        Assert.Equal(["DELETE", "GET", "PATCH", "POST", "PUT"], response.Items.Select(m => m.Name));
        Assert.Equal(5, response.TotalCount);
    }

    [Fact]
    public async Task List_ByPartialName_ReturnsMatches()
    {
        var response = await ListAsync(name: "PO");

        Assert.Equal("POST", Assert.Single(response.Items).Name);
        Assert.Equal(1, response.TotalCount);
    }

    [Fact]
    public async Task List_Paged_ReturnsThePageAndTheTotal()
    {
        var response = await ListAsync(pageNumber: 2, pageSize: 2);

        Assert.Equal(["PATCH", "POST"], response.Items.Select(m => m.Name));
        Assert.Equal(5, response.TotalCount);
    }

    [Fact]
    public async Task List_PageBeyondTheLast_ReturnsNoItemsAndTheTotal()
    {
        var response = await ListAsync(pageNumber: 4, pageSize: 2);

        Assert.Empty(response.Items);
        Assert.Equal(5, response.TotalCount);
    }

    [Theory]
    [InlineData(null, null, null, true)]
    [InlineData("GET", 1, 100, true)]
    [InlineData("12345678901", null, null, false)]
    [InlineData(null, 0, null, false)]
    [InlineData(null, null, 0, false)]
    [InlineData(null, null, 101, false)]
    public void Validator_Parameters(string? name, int? pageNumber, int? pageSize, bool expected)
    {
        var query = new GetRequestMethodsQuery { Name = name, PageNumber = pageNumber, PageSize = pageSize };

        Assert.Equal(expected, new GetRequestMethodsQueryValidator().Validate(query).IsValid);
    }
}
