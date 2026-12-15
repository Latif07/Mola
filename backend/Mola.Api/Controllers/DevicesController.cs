using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mola.Api.Data;
using Mola.Api.Models;

namespace Mola.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DevicesController : ControllerBase
{
    private readonly MolaDbContext _db;
    public DevicesController(MolaDbContext db) => _db = db;

    public record RedeemRequest(string Code, DevicePlatform Platform, string DeviceName);
    public record RedeemResponse(Guid DeviceId, Guid ChildId, string DeviceToken);

    // Çocuk cihazı eşleştirme kodunu kullanır. Auth YOK — cihaz henüz tanınmıyor;
    // kimlik, dönen cihaz token'ı ile sonraki çağrılarda sağlanacak.
    [HttpPost("redeem")]
    public async Task<IActionResult> Redeem(RedeemRequest req)
    {
        var now = DateTimeOffset.UtcNow;
        var pairing = await _db.PairingCodes
            .FirstOrDefaultAsync(p => p.Code == req.Code && p.UsedAt == null && p.ExpiresAt > now);
        if (pairing is null)
            return BadRequest(new { error = "Kod geçersiz veya süresi dolmuş." });

        // Ham token yalnızca burada döner; DB'de sadece SHA-256 hash'i saklanır.
        var rawToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        var tokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));

        var device = new Device
        {
            ChildId = pairing.ChildId,
            Platform = req.Platform,
            DeviceName = req.DeviceName,
            DeviceTokenHash = tokenHash,
            Status = DeviceStatus.Active,
            LastSeenAt = now
        };
        _db.Devices.Add(device);
        pairing.UsedAt = now;
        await _db.SaveChangesAsync();

        return Ok(new RedeemResponse(device.Id, device.ChildId, rawToken));
    }
}
