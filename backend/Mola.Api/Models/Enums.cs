namespace Mola.Api.Models;

public enum DevicePlatform
{
    Android = 1,
    iOS = 2
}

public enum DeviceStatus
{
    Pending = 0,   // eşleştirme bekleniyor
    Active = 1,    // bağlı ve çalışıyor
    Revoked = 2    // iptal edildi
}

public enum RuleType
{
    BlockApp = 1,    // uygulamayı tamamen engelle
    DailyLimit = 2,  // günlük süre limiti
    Schedule = 3,    // zaman planı (yatma/okul vb.)
    Focus = 4        // odak oturumu
}
