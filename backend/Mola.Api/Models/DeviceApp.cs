namespace Mola.Api.Models;

// Cihazda kurulu uygulama — ebeveyn kural tanımlarken bu listeden seçer.
public class DeviceApp
{
    public Guid Id { get; set; }

    public Guid DeviceId { get; set; }
    public Device? Device { get; set; }

    public string AppId { get; set; } = string.Empty; // Android package / iOS bundle id
    public string? Label { get; set; }
    public bool IsSystem { get; set; }
}
