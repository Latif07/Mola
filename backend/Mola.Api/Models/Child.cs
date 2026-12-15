namespace Mola.Api.Models;

public class Child
{
    public Guid Id { get; set; }

    public Guid ParentId { get; set; }
    public AppUser? Parent { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? AvatarColor { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<Device> Devices { get; set; } = new List<Device>();
    public ICollection<Rule> Rules { get; set; } = new List<Rule>();
    public ICollection<UsageReport> UsageReports { get; set; } = new List<UsageReport>();
}
