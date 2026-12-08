using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using SensorHub.Application.Users;

namespace SensorHub.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    public AuthController (AuthService authService)
    {
        _authService = authService;
    }
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        try
        {
            await _authService.RegisterAsync(request.Email, request.Password);
            return Ok();
        }
        catch(InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        try
        {
            var user = await _authService.LoginAsync(request.Email, request.Password);
            return Ok(new { user.Id, user.Email, user.Role});
        }
        catch(InvalidOperationException ex)
        {
            return Unauthorized(ex.Message);
        }
    }
}
public record RegisterRequest(string Email, string Password);
public record LoginRequest(string Email, string Password);