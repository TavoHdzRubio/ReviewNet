using Mantenimiento.Application.Modules.DTOs;
using Mantenimiento.Application.Modules.Validators;

namespace Application.UnitTests.Modules;

public class ModuleValidatorTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_BlankName_IsInvalid(string name)
    {
        var result = new CreateModuleCommandValidator().Validate(new CreateModuleCommand { Name = name });

        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData(100, 250, true)]
    [InlineData(101, 250, false)]
    [InlineData(100, 251, false)]
    public void Create_Lengths_MatchTheDatabaseLimits(int nameLength, int descriptionLength, bool expected)
    {
        var command = new CreateModuleCommand
        {
            Name = new string('a', nameLength),
            Description = new string('a', descriptionLength)
        };

        var result = new CreateModuleCommandValidator().Validate(command);

        Assert.Equal(expected, result.IsValid);
    }

    [Fact]
    public void Update_WithoutActive_IsInvalid()
    {
        var command = new UpdateModuleCommand { Id = 1, Name = "Equipos" };

        var result = new UpdateModuleCommandValidator().Validate(command);

        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData(null, null, true)]
    [InlineData(1, 100, true)]
    [InlineData(0, 10, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, 101, false)]
    [InlineData(int.MaxValue, 100, false)]
    public void List_Pagination_RespectsLimits(int? pageNumber, int? pageSize, bool expected)
    {
        var query = new GetModulesQuery { PageNumber = pageNumber, PageSize = pageSize };

        var result = new GetModulesQueryValidator().Validate(query);

        Assert.Equal(expected, result.IsValid);
    }
}
