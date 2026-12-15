namespace Mola.Api.Models;

// Çocuğun cihazı — engellemeyi yapan taraf. Her cihazın ayrı, iptal edilebilir token'ı vardır.
public class Device
{
    public Guid Id { get; set; }

    public Guid ChildId { get; set; }
    public Child? Child { get; set; }

    public DevicePlatform Platform { get; set; }
    public string DeviceName { get; set; } = string.Empty;

    public string? PushToken { get; set; }        // FCM / APNs
    public string? DeviceTokenHash { get; set; }   // cihaz token'ının hash'i (ham token saklanmaz)

    public DeviceStatus Status { get; set; } = DeviceStatus.Pending;
    public DateTimeOffset? LastSeenAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<DeviceApp> Apps { get; set; } = new List<DeviceApp>();
}
