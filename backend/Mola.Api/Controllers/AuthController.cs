using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Mola.Api.Auth;
using Mola.Api.Models;
using Mola.Api.Security;

namespace Mola.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _users;
    private readonly TokenService _tokens;

    private readonly LoginGate _gate;

    public AuthController(UserManager<AppUser> users, TokenService tokens, LoginGate gate)
    {
        _users = users;
        _tokens = tokens;
        _gate = gate;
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
    [Throttle(Throttling.Login)]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        // One attempt at a time per account, so parallel guesses cannot outrun the lockout counter.
        using var turn = await _gate.EnterAsync(_users.NormalizeEmail(req.Email), HttpContext.RequestAborted);

        var user = await _users.FindByEmailAsync(req.Email);
        // Locked accounts get the same answer as a wrong password, to avoid revealing which e-mails exist.
        if (user is null || await _users.IsLockedOutAsync(user))
            return Unauthorized();

        if (!await _users.CheckPasswordAsync(user, req.Password))
        {
            await _users.AccessFailedAsync(user);
            return Unauthorized();
        }

        await _users.ResetAccessFailedCountAsync(user);

        var (token, expiresAt) = _tokens.CreateAccessToken(user);
        return Ok(new AuthResponse(token, expiresAt));
    }
}
