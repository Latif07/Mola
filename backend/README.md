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
İskelet: health endpoint + CORS + EF Core DbContext placeholder.
Veri modeli (Account/Child/Device/Rule/Limit/Report) `docs/GEREKSINIMLER.md` netleşince eklenecek.

## Yapılacaklar
- [ ] Veri modeli + ilk migration (`dotnet ef migrations add Init`)
- [ ] Kimlik/oturum (ebeveyn hesabı) — JWT
- [ ] Cihaz eşleştirme (pairing) uç noktaları
- [ ] Push (FCM/APNs) entegrasyonu
