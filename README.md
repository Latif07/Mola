# Mola 🟢

## Bu proje ne?

**Ebeveynin çocuğun telefonunda ekran süresini sınırlayacağı uygulama.**

- **Kimin için:** Anne babalar
- **Durum:** Başlangıç aşamasında: yalnız sunucu tarafı başladı; telefon uygulaması ve web paneli henüz yazılmadı.

> Android için ebeveyn kontrolü / ekran süresi ve uygulama engelleme uygulaması.
> iOS'taki **Pausii** ([App Store](https://apps.apple.com/us/app/pausii-parental-controls/id6817598821)) benzeri bir uygulamanın Android karşılığı.

**Durum:** 🏗️ Stack kilitlendi, iskelet kuruluyor. Çift cihaz + bulut; Android + iOS + Web.
**Repo adı** `mola` ("ara/mola" anlamında) geçici; istenirse tek komutla değiştirilebilir.

## Stack
- **Backend:** ASP.NET Core Web API + SQL Server + EF Core → `backend/`
- **Web paneli (ebeveyn):** React (Vite + TS) → `web/`
- **Mobil (ebeveyn + çocuk):** React Native (Expo + TS) → `mobile/`
- **Model:** çift cihaz + bulut. Engelleme yalnızca çocuk mobil uygulamasında ve native.
  Web engelleme yapamaz (sadece yönetim). Mimari: `docs/MIMARI.md`

---

## Bu nedir?

Ebeveynin, çocuğun Android cihazında **ekran süresini sınırlaması**, **belirli uygulamaları
engellemesi** ve **odak/zaman planı** kurabilmesi için bir uygulama. Pausii gibi sade, gizliliğe
saygılı (tercihen cihaz-içi/hesapsız) bir deneyim hedefliyoruz.

Bu depo şimdilik bir **iskelet**: araştırma + gereksinimler burada duruyor, detaylar sonra dolacak.

---

## Çekirdek özellikler (ilk sürüm hedefi)

| Özellik | Açıklama | Zorluk |
|---|---|---|
| Uygulama engelleme | Seçilen uygulamalar açılınca engel ekranı göster | Orta |
| Günlük ekran süresi limiti | Uygulama başına / toplam günlük limit | Orta |
| Zaman planı (schedule) | Yatma saati, ders saati gibi aralıklarda engelleme | Orta |
| Odak oturumu | Belirli süre boyunca dikkat dağıtan uygulamaları kilitle | Kolay–Orta |
| PIN korumalı ebeveyn modu | Ayarları yalnızca ebeveyn değiştirebilsin (ör. 6 haneli PIN) | Kolay |
| Kullanım raporu | Hangi uygulama ne kadar kullanıldı | Kolay (UsageStats'tan) |

**Sonraki aşama (opsiyonel):** web/içerik filtresi, konum & geofencing, uninstall/bypass koruması,
çoklu cihaz / uzaktan yönetim.

---

## Önemli teknik gerçek: Android'de resmî "Screen Time API" YOK

iOS'un aksine Android'de Apple'ın Screen Time (FamilyControls / DeviceActivity) API'sinin birebir
karşılığı **yoktur**. Benzer işlevi **üç mekanizmayı birleştirerek** kendimiz kurarız:

1. **`UsageStatsManager`** — ön planda hangi uygulamanın olduğunu öğrenmek ve kullanım istatistiği
   (`PACKAGE_USAGE_STATS` izni, kullanıcı Ayarlar'dan elle verir).
2. **Foreground Service** — arka planda sürekli çalışıp ön plandaki uygulamayı ~700 ms'de bir
   yoklar. Android 14+ için servis tipi `specialUse` olmalı ve review için açıklama `property`'si gerekir.
3. **System Overlay** (`SYSTEM_ALERT_WINDOW` / "Diğer uygulamaların üzerine çiz") — engelli bir
   uygulama açılınca üstüne "engel ekranı" çizer.
4. **BootReceiver** — cihaz yeniden başlayınca engellemeyi geri yükler.

Detaylı mimari ve alternatifler (AccessibilityService, DevicePolicyManager) için → [`docs/ARASTIRMA.md`](docs/ARASTIRMA.md)

---

## Monorepo düzeni
```
mola/
├─ backend/   ASP.NET Core Web API (Mola.Api)
├─ web/       React (ebeveyn paneli)
├─ mobile/    React Native (ebeveyn + çocuk)
└─ docs/      araştırma, gereksinim, mimari
```

---

## Yol haritası

- [x] Teknoloji yığınına karar ver (RN + React web + ASP.NET Core)
- [x] Proje iskeletini oluştur
- [ ] Gereksinim analizini kesinleştir (`docs/GEREKSINIMLER.md`) — veri modeli, pairing, push
- [ ] Backend veri modeli + ilk migration
- [ ] Kimlik/oturum + cihaz eşleştirme (pairing)
- [ ] Engelleme native modülü PoC (önce Android)
- [ ] Google Play politika + iOS Family Controls entitlement süreci

---

## Dosyalar

- [`docs/MIMARI.md`](docs/MIMARI.md) — mimari, parçalar, veri modeli ve API taslağı
- [`docs/TASARIM.md`](docs/TASARIM.md) — veri modeli, eşleştirme (pairing) ve kimlik tasarım önerisi
- [`docs/ARASTIRMA.md`](docs/ARASTIRMA.md) — teknik araştırma, API'ler, Play Store politikası, riskler
- [`docs/RAKIP-ANALIZI.md`](docs/RAKIP-ANALIZI.md) — rakip tablosu + özellik backlog'u (P0/P1/P2)
- [`docs/GEREKSINIMLER.md`](docs/GEREKSINIMLER.md) — gereksinim analizi şablonu (doldurulacak)
