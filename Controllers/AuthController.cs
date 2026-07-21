using ToDoList.Services;
using ToDoList.Dtos.Auth;
using Microsoft.AspNetCore.Mvc;

namespace ToDoList.Controllers;
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        var user = await _authService.RegisterAsync(request, ct);
        var (token, expiresAt) = _authService.GenerateToken(user);
        var response = new LoginResponse
        {
            Token = token,
            Username = user.Username,
            ExpiresAt = expiresAt
        };

        return CreatedAtAction(null, null, response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var response = await _authService.LoginAsync(request, ct);

        return Ok(response);
    }
}