# Mola 🟢

## Bu proje ne?

**Ebeveynin çocuğun telefonunda ekran süresini sınırlayacağı uygulama.**

- **Kimin için:** Anne babalar
- **Nasıl:** Çocuğun Android telefonuna kurulur; ebeveyn ayarları aynı telefonda PIN ile açar. Hesap ve sunucu gerekmez.
- **Durum:** Başlangıç aşamasında: telefon uygulaması henüz yazılmadı. Önce ebeveynlerle görüşülecek.

> Android için ebeveyn kontrolü / ekran süresi ve uygulama engelleme uygulaması.
> **Kapsam (2026-12-28): tek cihaz, yalnız Android.** Ayrıntı: [`docs/KARAR.md`](docs/KARAR.md)
>
> iOS'taki **Pausii** ([App Store](https://apps.apple.com/us/app/pausii-parental-controls/id6817598821)) benzeri bir uygulamanın Android karşılığı.

**Repo adı** `mola` ("ara/mola" anlamında) geçici; istenirse tek komutla değiştirilebilir.

## Stack
- **İlk sürüm:** tek Android uygulaması, veriler telefonda → `mobile/`. Engelleme native (Kotlin) yazılır;
  arayüzün React Native mi Kotlin mi olacağı açık.
- **Ertelendi:** sunucu (`backend/`, ASP.NET Core + SQL Server; kodu ve testleri duruyor), web paneli (`web/`), iOS.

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
çoklu cihaz / uzaktan yönetim (ertelenen sunucu ve web paneli bunun içindi).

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
├─ mobile/    Android uygulaması (ilk sürüm)
├─ backend/   ASP.NET Core Web API (ertelendi)
├─ web/       React ebeveyn paneli (ertelendi)
└─ docs/      araştırma, gereksinim, mimari
```

---

## Yol haritası

- [x] Proje iskeletini oluştur
- [x] Kapsam kararı: tek cihaz, yalnız Android (`docs/KARAR.md`)
- [ ] Ebeveyn görüşmeleri
- [ ] Android engelleme denemesi
- [ ] Ekran taslakları ve açık soruların cevabı (`docs/GEREKSINIMLER.md`)
- [ ] İlk sürüm: engelleme, günlük süre, zaman planı, PIN, kullanım raporu
- [ ] Google Play politikası (izin beyanları, gizlilik metni)

Ertelendi: sunucu, hesap ve cihaz eşleştirme, web paneli, iOS.

---

## Dosyalar

- [`docs/KARAR.md`](docs/KARAR.md) — geçerli kapsam kararı; diğer belgelerle çelişirse bu geçerli
- [`docs/MIMARI.md`](docs/MIMARI.md) — ertelenen çift cihaz + bulut mimarisi
- [`docs/TASARIM.md`](docs/TASARIM.md) — ertelenen veri modeli, eşleştirme (pairing) ve kimlik tasarımı
- [`docs/ARASTIRMA.md`](docs/ARASTIRMA.md) — teknik araştırma, API'ler, Play Store politikası, riskler
- [`docs/RAKIP-ANALIZI.md`](docs/RAKIP-ANALIZI.md) — rakip tablosu + özellik backlog'u (P0/P1/P2)
- [`docs/GEREKSINIMLER.md`](docs/GEREKSINIMLER.md) — gereksinim analizi şablonu (doldurulacak)
