using Mantenimiento.Infrastructure.Authentication;

namespace Infrastructure.UnitTests.Authentication;

public class PasswordHasherTests
{
    private readonly PasswordHasher _passwordHasher;

    public PasswordHasherTests()
    {
        _passwordHasher = new PasswordHasher();
    }

    [Fact]
    public void HashPassword_ShouldReturnHashedPassword()
    {
        // Arrange
        var password = "TestPassword123!";

        // Act
        var hashedPassword = _passwordHasher.Hash(password);

        // Assert
        Assert.NotNull(hashedPassword);
        Assert.NotEqual(password, hashedPassword);
    }

    [Fact]
    public void VerifyPassword_ShouldReturnTrueForValidPassword()
    {
        // Arrange
        var password = "TestPassword123!";
        var hashedPassword = _passwordHasher.Hash(password);

        // Act
        var isValid = _passwordHasher.Verify(hashedPassword, password);

        // Assert
        Assert.True(isValid);
    }

    [Fact]
    public void VerifyPassword_ShouldReturnFalseForInvalidPassword()
    {
        // Arrange
        var password = "TestPassword123!";
        var invalidPassword = "WrongPassword!";
        var hashedPassword = _passwordHasher.Hash(password);

        // Act
        var isValid = _passwordHasher.Verify(hashedPassword, invalidPassword);

        // Assert
        Assert.False(isValid);
    }
}