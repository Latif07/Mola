using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mola.Api.Data;
using Mola.Api.Models;

namespace Mola.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ChildrenController : ControllerBase
{
    private readonly MolaDbContext _db;
    public ChildrenController(MolaDbContext db) => _db = db;

    // JWT'den oturum açan ebeveynin Id'si.
    private Guid ParentId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public record CreateChildRequest(string Name, string? AvatarColor);
    public record ChildResponse(Guid Id, string Name, string? AvatarColor, DateTimeOffset CreatedAt);
    public record PairingCodeResponse(string Code, string QrPayload, DateTimeOffset ExpiresAt);

    // Ebeveynin çocuklarını listele.
    [HttpGet]
    public async Task<IActionResult> List()
    {
        var children = await _db.Children
            .Where(c => c.ParentId == ParentId)
            .OrderBy(c => c.CreatedAt)
            .Select(c => new ChildResponse(c.Id, c.Name, c.AvatarColor, c.CreatedAt))
            .ToListAsync();
        return Ok(children);
    }

    // Çocuk ekle.
    [HttpPost]
    public async Task<IActionResult> Create(CreateChildRequest req)
    {
        var child = new Child { ParentId = ParentId, Name = req.Name, AvatarColor = req.AvatarColor };
        _db.Children.Add(child);
        await _db.SaveChangesAsync();
        return Ok(new ChildResponse(child.Id, child.Name, child.AvatarColor, child.CreatedAt));
    }

    // Çocuk için eşleştirme kodu + QR içeriği üret (10 dk geçerli, tek kullanımlık).
    [HttpPost("{id:guid}/pairing-code")]
    public async Task<IActionResult> CreatePairingCode(Guid id)
    {
        var child = await _db.Children.FirstOrDefaultAsync(c => c.Id == id && c.ParentId == ParentId);
        if (child is null) return NotFound();

        var code = Random.Shared.Next(0, 1_000_000).ToString("D6");
        var pairing = new PairingCode
        {
            ChildId = child.Id,
            Code = code,
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(10)
        };
        _db.PairingCodes.Add(pairing);
        await _db.SaveChangesAsync();

        // Cihaz uygulaması bu içeriği QR olarak gösterir/okur.
        var qrPayload = $"mola://pair?code={code}";
        return Ok(new PairingCodeResponse(code, qrPayload, pairing.ExpiresAt));
    }
}
