namespace Mola.Api.Models;

// Tek tablo + ConfigJson yaklaşımı: tip ConfigJson'ın şemasını belirler.
//  DailyLimit → { "minutes": 60 }
//  Schedule   → { "days": ["Mon","Tue"], "start": "22:00", "end": "07:00", "scope": "all" }
//  Focus      → { "minutes": 50, "cancelable": false }
//  BlockApp   → {} (TargetAppId yeterli)
public class Rule
{
    public Guid Id { get; set; }

    public Guid ChildId { get; set; }
    public Child? Child { get; set; }

    public RuleType Type { get; set; }
    public string? TargetAppId { get; set; }  // tek uygulama hedefliyorsa
    public string ConfigJson { get; set; } = "{}";
    public bool Enabled { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
