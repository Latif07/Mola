namespace Mola.Api.Models;

// Çocuk cihazını bağlamak için kısa ömürlü, tek kullanımlık kod (QR da aynı kodu taşır).
public class PairingCode
{
    public Guid Id { get; set; }

    public Guid ChildId { get; set; }
    public Child? Child { get; set; }

    public string Code { get; set; } = string.Empty; // 6 haneli
    public DateTimeOffset ExpiresAt { get; set; }     // ~10 dk
    public DateTimeOffset? UsedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
