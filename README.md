# Mola 🟢

> Android için ebeveyn kontrolü / ekran süresi ve uygulama engelleme uygulaması.
> iOS'taki **Pausii** ([App Store](https://apps.apple.com/us/app/pausii-parental-controls/id6817598821)) benzeri bir uygulamanın Android karşılığı.

**Durum:** 🌱 Fikir / araştırma aşaması. Kod henüz yok — önce gereksinim analizi.
**Repo adı** `mola` ("ara/mola" anlamında) geçici; istenirse tek komutla değiştirilebilir.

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

## Teknoloji seçimi (karar bekliyor)

- **Native Kotlin + Jetpack Compose (Material 3)** — en sağlam, native API'lere en yakın. _Önerilen._
- **Flutter** — tek kod tabanı, ama engelleme için `MethodChannel` ile native tarafa köprü gerekir.
- **React Native / Expo** — `expo-app-blocker` gibi hazır modüller var.

> Not: Uygulama native sistem API'lerine çok bağımlı olduğundan, cross-platform seçilse bile
> engelleme mantığı yine native (Kotlin) yazılacaktır.

---

## Yol haritası

- [ ] Gereksinim analizini kesinleştir (`docs/GEREKSINIMLER.md`)
- [ ] Teknoloji yığınına karar ver (Kotlin vs Flutter)
- [ ] Google Play politika uyumunu netleştir (AccessibilityService kullanılacak mı?)
- [ ] MVP kapsamını dondur
- [ ] Proje iskeletini oluştur (Android Studio)
- [ ] İzin akışı (onboarding) tasarımı
- [ ] Engelleme motoru PoC

---

## Dosyalar

- [`docs/ARASTIRMA.md`](docs/ARASTIRMA.md) — teknik araştırma, API'ler, Play Store politikası, riskler
- [`docs/GEREKSINIMLER.md`](docs/GEREKSINIMLER.md) — gereksinim analizi şablonu (doldurulacak)
