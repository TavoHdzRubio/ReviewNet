using Mantenimiento.Application.Permissions.DTOs;
using Mantenimiento.Application.Permissions.Validators;

namespace Application.UnitTests.Permissions;

public class PermissionValidatorTests
{
    private static CreatePermissionCommand ValidCreate() => new()
    {
        Name = "Listar módulos",
        Description = "Lista los módulos",
        Route = "/api/modules",
        MethodId = 1,
        Key = "modules.list",
        ModuleId = 1
    };

    private static UpdatePermissionCommand ValidUpdate() => new()
    {
        Id = 1,
        Name = "Listar módulos",
        Description = "Lista los módulos",
        Route = "/api/modules",
        MethodId = 1,
        Key = "modules.list",
        ModuleId = 1,
        Active = true
    };

    [Fact]
    public void Create_ValidData_IsValid()
    {
        Assert.True(new CreatePermissionCommandValidator().Validate(ValidCreate()).IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_BlankName_IsInvalid(string name)
    {
        var command = ValidCreate();
        command.Name = name;

        Assert.False(new CreatePermissionCommandValidator().Validate(command).IsValid);
    }

    [Theory]
    [InlineData(100, 250, true)]
    [InlineData(101, 250, false)]
    [InlineData(100, 251, false)]
    public void Create_NameAndDescriptionLengths_MatchTheDatabaseLimits(int nameLength, int descriptionLength, bool expected)
    {
        var command = ValidCreate();
        command.Name = new string('a', nameLength);
        command.Description = new string('a', descriptionLength);

        Assert.Equal(expected, new CreatePermissionCommandValidator().Validate(command).IsValid);
    }

    [Theory]
    [InlineData("modules.create", true)]
    [InlineData("maintenance-orders.list", true)]
    [InlineData("modules.orders.read", true)]
    [InlineData("Modules.Create", false)]
    [InlineData("modules", false)]
    [InlineData("modules.", false)]
    [InlineData(".create", false)]
    [InlineData("modules create", false)]
    [InlineData("1modules.create", false)]
    [InlineData("", false)]
    public void Create_KeyFormat(string key, bool expected)
    {
        var command = ValidCreate();
        command.Key = key;

        Assert.Equal(expected, new CreatePermissionCommandValidator().Validate(command).IsValid);
    }

    [Fact]
    public void Create_KeyOf101Characters_IsInvalid()
    {
        var command = ValidCreate();
        command.Key = "a." + new string('a', 99);

        Assert.False(new CreatePermissionCommandValidator().Validate(command).IsValid);
    }

    [Theory]
    [InlineData("/api/modules", true)]
    [InlineData("/api/modules/{id}", true)]
    [InlineData("/", true)]
    [InlineData("api/modules", false)]
    [InlineData("GET /api/modules", false)]
    [InlineData("/api/modules ?x=1", false)]
    [InlineData("/api/modules?x=1", false)]
    [InlineData("/api/modules#top", false)]
    [InlineData("/api/my modules", false)]
    [InlineData("", false)]
    public void Create_RouteFormat(string route, bool expected)
    {
        var command = ValidCreate();
        command.Route = route;

        Assert.Equal(expected, new CreatePermissionCommandValidator().Validate(command).IsValid);
    }

    [Fact]
    public void Create_RouteOf201Characters_IsInvalid()
    {
        var command = ValidCreate();
        command.Route = "/" + new string('a', 200);

        Assert.False(new CreatePermissionCommandValidator().Validate(command).IsValid);
    }

    [Fact]
    public void Create_RouteOf200Characters_IsValid()
    {
        var command = ValidCreate();
        command.Route = "/" + new string('a', 199);

        Assert.True(new CreatePermissionCommandValidator().Validate(command).IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_NonPositiveMethodOrModule_IsInvalid(int id)
    {
        var withMethod = ValidCreate();
        withMethod.MethodId = id;
        var withModule = ValidCreate();
        withModule.ModuleId = id;

        Assert.False(new CreatePermissionCommandValidator().Validate(withMethod).IsValid);
        Assert.False(new CreatePermissionCommandValidator().Validate(withModule).IsValid);
    }

    [Fact]
    public void Update_ValidData_IsValid()
    {
        Assert.True(new UpdatePermissionCommandValidator().Validate(ValidUpdate()).IsValid);
    }

    [Fact]
    public void Update_WithoutActive_IsInvalid()
    {
        var command = ValidUpdate();
        command.Active = null;

        Assert.False(new UpdatePermissionCommandValidator().Validate(command).IsValid);
    }

    [Fact]
    public void Update_IdZero_IsInvalid()
    {
        var command = ValidUpdate();
        command.Id = 0;

        Assert.False(new UpdatePermissionCommandValidator().Validate(command).IsValid);
    }

    [Theory]
    [InlineData(null, null, null, null, true)]
    [InlineData(1, 1, 1, 100, true)]
    [InlineData(0, null, null, null, false)]
    [InlineData(null, 0, null, null, false)]
    [InlineData(null, null, 0, null, false)]
    [InlineData(null, null, null, 0, false)]
    [InlineData(null, null, null, 101, false)]
    public void List_Parameters(int? moduleId, int? methodId, int? pageNumber, int? pageSize, bool expected)
    {
        var query = new GetPermissionsQuery
        {
            ModuleId = moduleId,
            MethodId = methodId,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        Assert.Equal(expected, new GetPermissionsQueryValidator().Validate(query).IsValid);
    }

    [Fact]
    public void List_NameOf101Characters_IsInvalid()
    {
        var query = new GetPermissionsQuery { Name = new string('a', 101) };

        Assert.False(new GetPermissionsQueryValidator().Validate(query).IsValid);
    }

    [Fact]
    public void GetByIdAndDelete_IdZero_IsInvalid()
    {
        Assert.False(new GetPermissionByIdQueryValidator().Validate(new GetPermissionByIdQuery(0)).IsValid);
        Assert.False(new DeletePermissionCommandValidator().Validate(new DeletePermissionCommand(0)).IsValid);
    }
}
