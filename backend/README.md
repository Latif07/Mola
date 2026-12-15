# Mola — Backend (ASP.NET Core Web API)

Bulut API: kurallar, cihazlar, raporlar, kimlik. SQL Server + EF Core.

## Çalıştırma
```bash
cd backend/Mola.Api
dotnet restore
dotnet run
```
Swagger: `https://localhost:xxxx/swagger` · Sağlık: `GET /api/health`

## Durum
Veri modeli yazıldı: `Models/` (AppUser, Child, Device, DeviceApp, Rule, UsageReport, PairingCode)
+ `Data/MolaDbContext.cs` (ASP.NET Core Identity + uygulama tabloları). Tasarım: `docs/TASARIM.md`.

## İlk migration (kendi makinende)
> Not: Bu ortamda .NET SDK olmadığı için migration burada üretilmedi; aşağıdaki komutları sen çalıştır.
```bash
cd backend/Mola.Api
dotnet tool install --global dotnet-ef   # bir kez
dotnet restore
dotnet ef migrations add Init
dotnet ef database update                # SQL Server bağlantısı appsettings'ten
```

## Yapılacaklar
- [x] Veri modeli + DbContext
- [ ] İlk migration'ı üret (yukarıdaki komut) ve derlemeyi doğrula
- [ ] Kimlik/oturum uç noktaları (register/login) — JWT üretimi + `AddAuthentication().AddJwtBearer(...)`
- [ ] Çocuk & cihaz eşleştirme (pairing) uç noktaları (QR + 6 haneli kod)
- [ ] Kural ve kullanım raporu uç noktaları
- [ ] Push (FCM/APNs) entegrasyonu
