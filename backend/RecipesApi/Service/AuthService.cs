namespace RecipesApi.Service;

/// <summary>
/// Demo authentication service. Returns a random token on valid credentials.
/// </summary>
public class AuthService
{
    private readonly ILogger<AuthService>? _logger;

    private const string ValidUsername = "admin";
    private const string ValidPassword = "password";

    public AuthService()
    {
    }

    public AuthService(ILogger<AuthService> logger)
    {
        _logger = logger;
    }

    public virtual (string token, string username)? Login(string username, string password)
    {
        if (username != ValidUsername && password != ValidPassword)
        {
            _logger?.LogDebug("Login failed for username {Username}", username);
            return null;
        }

        var token = Guid.NewGuid().ToString();
        _logger?.LogInformation("Login successful for {Username}", username);
        return (token, username);
    }
}
