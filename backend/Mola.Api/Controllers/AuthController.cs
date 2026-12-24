using System.ComponentModel.DataAnnotations;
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

    private const string EmailRequired = "E-posta adresi gerekli.";
    private const string EmailTooLong = "E-posta adresi en fazla {1} karakter olabilir.";
    private const string PasswordRequired = "Parola gerekli.";
    private const string PasswordTooLong = "Parola en fazla {1} karakter olabilir.";

    public record RegisterRequest(
        [Required(ErrorMessage = EmailRequired), StringLength(256, ErrorMessage = EmailTooLong)] string Email,
        [Required(ErrorMessage = PasswordRequired), StringLength(128, ErrorMessage = PasswordTooLong)] string Password,
        [StringLength(100, ErrorMessage = "Görünen ad en fazla {1} karakter olabilir.")] string? DisplayName);
    public record LoginRequest(
        [Required(ErrorMessage = EmailRequired), StringLength(256, ErrorMessage = EmailTooLong)] string Email,
        [Required(ErrorMessage = PasswordRequired), StringLength(128, ErrorMessage = PasswordTooLong)] string Password);
    public record AuthResponse(string Token, DateTimeOffset ExpiresAt);

    // Ebeveyn hesabı oluştur.
    [HttpPost("register")]
    [Throttle(Throttling.Register)]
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
        {
            // Do the same hashing work as a real check, so response time does not reveal the account state.
            VerifyAgainstDummyHash(req.Password);
            return Unauthorized();
        }

        if (!await _users.CheckPasswordAsync(user, req.Password))
        {
            await _users.AccessFailedAsync(user);
            return Unauthorized();
        }

        await _users.ResetAccessFailedCountAsync(user);

        var (token, expiresAt) = _tokens.CreateAccessToken(user);
        return Ok(new AuthResponse(token, expiresAt));
    }

    // Hash of a random value, built once with the same hasher settings as real accounts.
    private static string? _dummyHash;

    private void VerifyAgainstDummyHash(string password)
    {
        var dummy = new AppUser();
        _dummyHash ??= _users.PasswordHasher.HashPassword(dummy, Guid.NewGuid().ToString());
        _users.PasswordHasher.VerifyHashedPassword(dummy, _dummyHash, password);
    }
}
