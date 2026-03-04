using Microsoft.AspNetCore.Mvc;
using miimbo_backend.DTOs;
using miimbo_backend.Services;

namespace miimbo_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService) => _userService = userService;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { ok = false, message = "Email y contraseña son requeridos" });

        var (ok, message, user) = await _userService.RegisterAsync(request, ct);

        if (!ok || user is null)
            return BadRequest(new { ok = false, message });

        var safeUser = new
        {
            user.Id,
            user.Name,
            user.Lastname,
            user.Email,
            user.CreatedAt,
            user.UpdatedAt
        };

        return Ok(new { ok = true, message, user = safeUser });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { ok = false, message = "Email y contraseña son requeridos" });

        var (ok, message, user) = await _userService.LoginAsync(request, ct);

        if (!ok || user is null)
            return Unauthorized(new { ok = false, message });

        var safeUser = new
        {
            user.Id,
            user.Name,
            user.Lastname,
            user.Email,
            user.CreatedAt,
            user.UpdatedAt
        };

        return Ok(new { ok = true, message, user = safeUser });
    }
}
