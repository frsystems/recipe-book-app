using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using RecipesApi.Controllers;
using RecipesApi.DTO;
using RecipesApi.Service;

namespace RecipesApi.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<AuthService> _authService = new();

    private AuthController CreateController() =>
        new(_authService.Object, Mock.Of<ILogger<AuthController>>());

    [Fact]
    public void Login_ValidCredentials_ReturnsOkWithLoginResponse()
    {
        var token = Guid.NewGuid().ToString();
        _authService.Setup(s => s.Login("admin", "password")).Returns((token, "admin"));

        var controller = CreateController();
        var result = controller.Login(new LoginRequest { Username = "admin", Password = "password" });

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<LoginResponse>(ok.Value);
        Assert.Equal(token, response.Token);
        Assert.Equal("admin", response.Username);
    }

    [Fact]
    public void Login_InvalidCredentials_ReturnsUnauthorized()
    {
        _authService.Setup(s => s.Login("admin", "wrongpassword")).Returns(((string, string)?)null);

        var controller = CreateController();
        var result = controller.Login(new LoginRequest { Username = "admin", Password = "wrongpassword" });

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public void Login_InvalidCredentials_RealService_ReturnsUnauthorized()
    {
        var realService = new AuthService();
        var controller = new AuthController(realService, Mock.Of<ILogger<AuthController>>());

        var result = controller.Login(new LoginRequest { Username = "admin", Password = "wrongpassword" });

        Assert.IsType<UnauthorizedResult>(result);
    }
}
