using RecipesApi.Service;

namespace RecipesApi.Tests.Service;

public class AuthServiceTests
{
    private static AuthService CreateService() => new();

    [Fact]
    public void Login_ValidCredentials_ReturnsTokenAndUsername()
    {
        var service = CreateService();

        var result = service.Login("admin", "password");

        Assert.NotNull(result);
        Assert.Equal("admin", result!.Value.username);
        Assert.False(string.IsNullOrEmpty(result.Value.token));
    }

    [Fact]
    public void Login_InvalidPassword_ReturnsNull()
    {
        var service = CreateService();

        var result = service.Login("admin", "wrongpassword");

        Assert.Null(result);
    }

    [Fact]
    public void Login_InvalidUsername_ReturnsNull()
    {
        var service = CreateService();

        var result = service.Login("notauser", "password");

        Assert.Null(result);
    }
}
