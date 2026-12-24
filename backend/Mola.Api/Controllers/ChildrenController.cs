using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mola.Api.Data;
using Mola.Api.Models;
using Mola.Api.Security;

namespace Mola.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ChildrenController : ControllerBase
{
    private const int MaxCodeAttempts = 10;

    private readonly MolaDbContext _db;
    private readonly PairingCodeGenerator _codes;

    public ChildrenController(MolaDbContext db, PairingCodeGenerator codes)
    {
        _db = db;
        _codes = codes;
    }

    // JWT'den oturum açan ebeveynin Id'si.
    private Guid ParentId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public record CreateChildRequest(
        [Required(ErrorMessage = "Ad gerekli."), StringLength(100, ErrorMessage = "Ad en fazla {1} karakter olabilir.")] string Name,
        [StringLength(20, ErrorMessage = "Renk en fazla {1} karakter olabilir.")] string? AvatarColor);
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

        // Retries cover a clash with an active code and concurrent inserts or redeems.
        for (var attempt = 1; attempt <= MaxCodeAttempts; attempt++)
        {
            var now = DateTimeOffset.UtcNow;
            var code = _codes.Next();
            var unused = await _db.PairingCodes
                .Where(p => p.UsedAt == null && (p.Code == code || p.ChildId == child.Id))
                .ToListAsync();
            if (unused.Any(p => p.Code == code && p.ExpiresAt > now)) continue;

            // A new code cancels this child's earlier ones; expired rows would keep the code reserved.
            _db.PairingCodes.RemoveRange(unused);
            var pairing = new PairingCode { ChildId = child.Id, Code = code, ExpiresAt = now.AddMinutes(10) };
            _db.PairingCodes.Add(pairing);
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException) when (attempt < MaxCodeAttempts)
            {
                _db.ChangeTracker.Clear();
                child = await _db.Children.FirstOrDefaultAsync(c => c.Id == id && c.ParentId == ParentId);
                if (child is null) return NotFound();
                continue;
            }

            // Cihaz uygulaması bu içeriği QR olarak gösterir/okur.
            var qrPayload = $"mola://pair?code={code}";
            return Ok(new PairingCodeResponse(code, qrPayload, pairing.ExpiresAt));
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable,
            new { error = "Kod üretilemedi, lütfen tekrar deneyin." });
    }
}
