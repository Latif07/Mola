# Mola — Backend (ASP.NET Core Web API)

> ⚠️ **Ertelendi (2026-12-28).** İlk sürüm tek cihaz ve yalnız Android: [`KARAR.md`](../docs/KARAR.md). Bu belge ertelenen sunucuyu anlatır; kod ve testler çalışır durumda tutuluyor.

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

## Veritabanı ve migration'lar
İlk migration `Mola.Api/Migrations/` altında. API açılışta veritabanını **kendisi güncellemez**; bu adım elle yapılır.

```bash
cd backend
dotnet tool restore                                   # dotnet-ef (.config/dotnet-tools.json)
dotnet ef database update --project Mola.Api          # yerel SQL Server (appsettings'teki bağlantı)
dotnet ef migrations script --idempotent --project Mola.Api -o mola.sql   # üretim: betiği inceleyip çalıştır
```
Model değişince `dotnet ef migrations add <Ad> --project Mola.Api` ile yeni migration ekle; unutulursa CI hata verir.
Migration dosyaları üretilmiş koddur, kapsama ölçümüne dahil değildir.

## Yapılacaklar
- [x] Veri modeli + DbContext
- [x] Kimlik/oturum uç noktaları (register/login) — JWT access token
- [x] Çocuk & cihaz eşleştirme (pairing) uç noktaları (QR + 6 haneli kod)
- [x] İlk migration
- [ ] Gerçek SQL Server veritabanını oluştur
- [ ] Cihaz token'ı doğrulama (device endpoints için auth handler)
- [ ] Refresh token (yenileme) + token iptali
- [ ] Kural ve kullanım raporu uç noktaları (cihaz çeker / gönderir)
- [ ] Push (FCM/APNs) entegrasyonu
