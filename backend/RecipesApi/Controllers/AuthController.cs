using Microsoft.AspNetCore.Mvc;
using RecipesApi.DTO;
using RecipesApi.Service;

namespace RecipesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(AuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var result = _authService.Login(request.Username, request.Password);
        if (result == null) return Unauthorized();

        return Ok(new LoginResponse
        {
            Token = result.Value.token,
            Username = result.Value.username,
        });
    }
}
