using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Mola.Api.Auth;
using Mola.Api.Models;

namespace Mola.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _users;
    private readonly TokenService _tokens;

    public AuthController(UserManager<AppUser> users, TokenService tokens)
    {
        _users = users;
        _tokens = tokens;
    }

    public record RegisterRequest(string Email, string Password, string? DisplayName);
    public record LoginRequest(string Email, string Password);
    public record AuthResponse(string Token, DateTimeOffset ExpiresAt);

    // Ebeveyn hesabı oluştur.
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        var user = new AppUser
        {
            UserName = req.Email,
            Email = req.Email,
            DisplayName = req.DisplayName
        };

        var result = await _users.CreateAsync(user, req.Password);
        if (!result.Succeeded)
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

        var (token, expiresAt) = _tokens.CreateAccessToken(user);
        return Ok(new AuthResponse(token, expiresAt));
    }

    // Giriş.
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var user = await _users.FindByEmailAsync(req.Email);
        if (user is null || !await _users.CheckPasswordAsync(user, req.Password))
            return Unauthorized();

        var (token, expiresAt) = _tokens.CreateAccessToken(user);
        return Ok(new AuthResponse(token, expiresAt));
    }
}
