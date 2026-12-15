# Mola — Backend (ASP.NET Core Web API)

Bulut API: kurallar, cihazlar, raporlar, kimlik. SQL Server + EF Core.

## Çalıştırma
```bash
cd backend/Mola.Api
dotnet restore
dotnet run
```
Swagger: `https://localhost:xxxx/swagger` · Sağlık: `GET /api/health`

## Uç noktalar
- `GET  /api/health` — sağlık kontrolü
- `POST /api/auth/register` — ebeveyn hesabı oluştur `{ email, password, displayName? }` → JWT
- `POST /api/auth/login` — giriş `{ email, password }` → JWT

## Durum
Veri modeli yazıldı: `Models/` (AppUser, Child, Device, DeviceApp, Rule, UsageReport, PairingCode)
+ `Data/MolaDbContext.cs` (ASP.NET Core Identity + uygulama tabloları).
Kimlik: ASP.NET Core Identity + JWT (`Auth/TokenService.cs`, `Controllers/AuthController.cs`,
Program.cs'de JwtBearer). Tasarım: `docs/TASARIM.md`.

> ⚠️ Güvenlik: `appsettings.json`'daki `Jwt:Key` yalnızca geliştirme içindir.
> Üretimde user-secrets/ortam değişkeni kullan (`dotnet user-secrets set "Jwt:Key" "..."`).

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
- [x] Kimlik/oturum uç noktaları (register/login) — JWT access token
- [ ] İlk migration'ı üret (yukarıdaki komut) ve derlemeyi doğrula
- [ ] Refresh token (yenileme) + token iptali
- [ ] Çocuk & cihaz eşleştirme (pairing) uç noktaları (QR + 6 haneli kod)
- [ ] Kural ve kullanım raporu uç noktaları
- [ ] Push (FCM/APNs) entegrasyonu
