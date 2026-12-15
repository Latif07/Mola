namespace Mola.Api.Models;

// Günlük, uygulama bazında kullanım özeti (cihazdan gönderilir).
public class UsageReport
{
    public Guid Id { get; set; }

    public Guid ChildId { get; set; }
    public Child? Child { get; set; }

    public Guid DeviceId { get; set; }
    public Device? Device { get; set; }

    public DateOnly Date { get; set; }
    public string AppId { get; set; } = string.Empty;
    public int UsageSeconds { get; set; }
    public int Opens { get; set; }
}
