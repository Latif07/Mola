using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mola.Api.Data;
using Mola.Api.Models;
using Mola.Api.Security;

namespace Mola.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DevicesController : ControllerBase
{
    private readonly MolaDbContext _db;
    public DevicesController(MolaDbContext db) => _db = db;

    public record RedeemRequest(
        [Required(ErrorMessage = "Kod gerekli."), StringLength(12, ErrorMessage = "Kod en fazla {1} karakter olabilir.")] string Code,
        [EnumDataType(typeof(DevicePlatform), ErrorMessage = "Geçersiz cihaz türü.")] DevicePlatform Platform,
        [Required(ErrorMessage = "Cihaz adı gerekli."), StringLength(200, ErrorMessage = "Cihaz adı en fazla {1} karakter olabilir.")] string DeviceName);
    public record RedeemResponse(Guid DeviceId, Guid ChildId, string DeviceToken);

    // Çocuk cihazı eşleştirme kodunu kullanır. Auth YOK — cihaz henüz tanınmıyor;
    // kimlik, dönen cihaz token'ı ile sonraki çağrılarda sağlanacak.
    [HttpPost("redeem")]
    [Throttle(Throttling.Redeem)]
    public async Task<IActionResult> Redeem(RedeemRequest req)
    {
        var now = DateTimeOffset.UtcNow;
        var pairing = await _db.PairingCodes
            .FirstOrDefaultAsync(p => p.Code == req.Code && p.UsedAt == null && p.ExpiresAt > now);
        if (pairing is null)
            return InvalidCode();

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
        try
        {
            // UsedAt is a concurrency token: if another request redeemed the code first,
            // the whole transaction (including the new device) is rolled back.
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return InvalidCode();
        }

        return Ok(new RedeemResponse(device.Id, device.ChildId, rawToken));
    }

    private BadRequestObjectResult InvalidCode() =>
        BadRequest(new { error = "Kod geçersiz veya süresi dolmuş." });
}
