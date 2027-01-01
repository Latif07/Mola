# Mimari (v1 — stack kilitlendi)

> ⚠️ **Ertelendi (2026-12-28).** İlk sürüm tek cihaz ve yalnız Android: [`KARAR.md`](KARAR.md). Bu belge ertelenen çift cihaz + bulut planını anlatır.

Karar tarihi: 2026-12-14.

## Stack
- **Backend:** ASP.NET Core Web API + SQL Server + EF Core
- **Mobil (ebeveyn + çocuk):** React Native
- **Web paneli (ebeveyn):** React
- **Model:** çift cihaz + bulut · platformlar: Android + iOS + Web

## Sistem parçaları

```
                 ┌─────────────────────────┐
                 │   Bulut Backend (API)    │  ASP.NET Core + SQL Server + EF Core
                 │  kurallar, cihazlar,     │
                 │  raporlar, kimlik        │
                 └───────────▲──────────────┘
                             │ HTTPS / REST (+ push)
         ┌───────────────────┼───────────────────┐
         │                   │                   │
┌────────┴────────┐ ┌────────┴────────┐ ┌────────┴────────┐
│  Web paneli      │ │ Ebeveyn mobil    │ │  Çocuk mobil     │
│  (React)         │ │ (React Native)   │ │ (React Native)   │
│  ebeveyn yönetir │ │ ebeveyn yönetir  │ │ ENGELLEMEYİ YAPAN │
└──────────────────┘ └──────────────────┘ └───────┬──────────┘
                                                   │ native modül
                                   ┌───────────────┴───────────────┐
                                   │ Android: UsageStats/Overlay/FS │
                                   │ iOS: FamilyControls/DeviceAct. │
                                   └────────────────────────────────┘
```

## Kritik gerçekler (tasarımı belirleyen)
- **Asıl engelleme yalnızca çocuk uygulamasında ve native yazılır.** React Native ortak UI/mantık
  sağlar; engelleme her OS için ayrı native modül (Android ve iOS tarafı birbirinden tamamen farklı).
- **Web engelleme yapamaz** — web yalnızca ebeveyn paneli (kural tanımla, rapor gör).
- **iOS tarafı Apple onayı ister:** Family Controls yetkisi (entitlement) başvurusu gerekir; bu süre alır.
- **Android tarafı Play politikası:** AccessibilityService kullanılırsa Permission Declaration Form +
  belirgin açıklama; `parental_control` beyanı. Detay: `docs/ARASTIRMA.md`.

## Önerilen monorepo düzeni
```
mola/
├─ backend/   ASP.NET Core Web API (Mola.Api)
├─ web/       React (ebeveyn paneli)  — Vite + TS
├─ mobile/    React Native (ebeveyn + çocuk)  — Expo + TS
└─ docs/      araştırma, gereksinim, mimari
```
> Not: Çocuk uygulamasındaki native engelleme için RN'de **config plugin + native module**
> (Android Kotlin, iOS Swift) gerekecek; Expo "bare/prebuild" akışıyla yönetilir.

## İlk kod adımları (MVP iskeleti)
1. `backend/` — ASP.NET Core Web API skeleton (health endpoint, EF Core DbContext placeholder, CORS). ✅ başladı
2. `web/` — Vite + React + TS bootstrap (komutlar `web/README.md`)
3. `mobile/` — Expo + React Native + TS bootstrap (komutlar `mobile/README.md`)
4. Kimlik/oturum (ebeveyn hesabı) ve cihaz eşleştirme (pairing) tasarımı — `GEREKSINIMLER.md` netleşince
5. Engelleme native modülü PoC (önce Android)

## Henüz KARAR BEKLEYEN (GEREKSINIMLER.md)
- Veri modeli (hesap, çocuk, cihaz, kural, limit, rapor) detayları
- Kimlik: kendi JWT'miz mi, hazır sağlayıcı mı
- Push bildirim altyapısı (FCM / APNs)
- Çocuk-ebeveyn eşleştirme akışı (QR/kod)
