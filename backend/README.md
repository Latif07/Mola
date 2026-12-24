# Mola — Backend (ASP.NET Core Web API)

Bulut API: kurallar, cihazlar, raporlar, kimlik. SQL Server + EF Core.

## Çalıştırma
```bash
cd backend/Mola.Api
dotnet restore
dotnet run
```
Swagger: `http://localhost:5000/swagger` (`dotnet run`, Development profiliyle açılır) · Sağlık: `GET /api/health`

## Güvenlik ayarları
- Development dışında API, `Jwt:Key` yer tutucu veya 32 bayttan kısaysa **açılmaz** (ortam değişkeni: `Jwt__Key`).
- CORS: `Cors:AllowedOrigins` (ör. `Cors__AllowedOrigins__0=https://panel.example.com`). Development'ta liste boşsa her origin serbest; diğer ortamlarda hiçbiri. Development dışında listede `*` varsa API **açılmaz**.
- Hız sınırı (dakikalık): `RateLimiting:RedeemPerIp`, `RedeemGlobal`, `LoginPerIp`, `RegisterPerIp`. Aşılırsa 429. Sayaçlar bellekte, API örneği başına.
- Alan sınırları: e-posta 256, parola 128, görünen ad 100 karakter.
- Yeni eşleştirme kodu, aynı çocuğun kullanılmamış eski kodlarını iptal eder.
- 5 hatalı parola → hesap 15 dakika kilitlenir.
- Ters vekil arkasında istemci IP'sinin doğru gelmesi için forwarded headers ayarlanmalı; yoksa herkes aynı kotayı paylaşır.

## Testler
```bash
cd backend
dotnet test
```
Testler SQL Server yerine geçici bir SQLite dosyası kullanır. Satır kapsaması %90 altındaysa `dotnet test` hata verir.

## Uç noktalar
- `GET  /api/health` — sağlık kontrolü
- `POST /api/auth/register` — ebeveyn hesabı oluştur `{ email, password, displayName? }` → JWT
- `POST /api/auth/login` — giriş `{ email, password }` → JWT
- `GET  /api/children` — ebeveynin çocukları *(JWT)*
- `POST /api/children` — çocuk ekle `{ name, avatarColor? }` *(JWT)*
- `POST /api/children/{id}/pairing-code` — eşleştirme kodu + QR içeriği (10 dk) *(JWT)*
- `POST /api/devices/redeem` — çocuk cihazı kodu kullanır `{ code, platform, deviceName }` → cihaz token'ı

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
- [x] Çocuk & cihaz eşleştirme (pairing) uç noktaları (QR + 6 haneli kod)
- [ ] İlk migration'ı üret (yukarıdaki komut) ve derlemeyi doğrula
- [ ] Cihaz token'ı doğrulama (device endpoints için auth handler)
- [ ] Refresh token (yenileme) + token iptali
- [ ] Kural ve kullanım raporu uç noktaları (cihaz çeker / gönderir)
- [ ] Push (FCM/APNs) entegrasyonu
