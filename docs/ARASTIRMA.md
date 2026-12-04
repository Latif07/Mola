# Teknik Araştırma — Android Ebeveyn Kontrolü / Ekran Süresi

Bu belge, Pausii benzeri bir Android uygulaması için yapılan araştırmanın özetidir.
Amaç: "neyi, nasıl yapabiliriz" sorularına doğrulanmış cevaplar.

---

## 1. Pausii benzeri uygulamalar ne yapıyor?

Pazardaki örnekler (Pausify, Pauzi, Qustodio, FamiSafe, Mobicip, Boomerang, Aura vb.) incelendiğinde
ortak özellik kümesi:

- **Ekran süresi yönetimi** — günlük/haftalık limitler, uygulama başına limit.
- **Uygulama engelleme** — seçilen uygulamaları tamamen veya zaman planına göre engelleme.
- **Odak oturumları / zaman planı** — yatma saati, okul saati, çalışma saati blokları.
- **İçerik/web filtresi** — uygunsuz içerik engelleme (genelde VPN veya özel tarayıcı ile).
- **Konum & geofencing** — çocuğun konumu, belirli bölgelere giriş/çıkış bildirimi.
- **Kullanım raporları** — hangi uygulama ne kadar.
- **Bypass koruması** — çocuğun uygulamayı kapatmasını/kaldırmasını engelleme.
- **Gizlilik yaklaşımı** — bazıları %100 cihaz-içi/hesapsız (ör. Pausify), bazıları bulut tabanlı.

**Pausify** özellikle bizim modele yakın: günlük limitler + odak oturumu + plan, Material 3 arayüz,
hesapsız/çevrimdışı, çocuk telefonunda 6 haneli PIN ile ebeveyn modu.

---

## 2. Android'de teknik yaklaşımlar

### Temel gerçek
Android'de iOS'un Screen Time API'sinin resmî karşılığı **yok**. Engelleme mantığını kendimiz kurarız.

### Yaklaşım A — UsageStatsManager + Foreground Service + Overlay (ÖNERİLEN)
En yaygın ve Play Store politikasına en uygun yöntem:

- `UsageStatsManager.queryEvents()` ile ön plandaki uygulamayı tespit et.
- Bir **Foreground Service** her ~700 ms'de yoklar; uygulama engelli listedeyse
  **System Overlay** penceresi çizip engel ekranını gösterir.
- Gerekli izinler:
  - `PACKAGE_USAGE_STATS` (Kullanım erişimi — Ayarlar'dan elle verilir)
  - `SYSTEM_ALERT_WINDOW` (Diğer uygulamaların üzerine çizme)
  - `FOREGROUND_SERVICE` (+ Android 14+ için tip `specialUse`)
  - `SCHEDULE_EXACT_ALARM` (geçici açma / zamanlı işlemler için, Android 12+)
  - `RECEIVE_BOOT_COMPLETED` (yeniden başlatmada geri yükleme)
- **Avantaj:** Ekranı okumaz → gizlilik dostu, Play onayı daha kolay.
- **Bilinen tuzak:** Sabit zaman penceresiyle sorgu yapınca boş sonuç gelip engel ekranı "titreyebilir".
  Çözüm: olay tamponunu doğru yönet, son bilinen ön plan uygulamasını sıfırlama.

### Yaklaşım B — AccessibilityService
- Pencere durum değişikliklerini (`windowStateChanged`) dinleyerek engelleme + **bypass koruması**
  (çocuğun uygulamayı Ayarlar'dan durdurmasını/kaldırmasını engelleme).
- **Güçlü ama riskli:** Tüm ekran içeriğini okuyabildiği için Google sıkı denetler.
  Mümkünse dar API (Yaklaşım A) tercih edilir; AccessibilityService yalnızca bypass koruması gibi
  gerçekten gerekli durumlar için.

### Yaklaşım C — DevicePolicyManager / Device Admin (MDM)
- En güçlü: `setLockTaskPackages()`, uygulama kaldırmayı engelleme, cihaz politikaları.
- Kurumsal/okul cihazları veya "özel çocuk cihazı" senaryosu için ideal; kurulumu en karmaşık olan.
- Tam potansiyel için cihazın "owner" olarak provizyonlanması gerekir.

> **Öneri:** MVP = Yaklaşım A. Bypass koruması gerekirse ikinci aşamada A + (kısıtlı) B.

---

## 3. Google Play politikası — DİKKAT

Ebeveyn kontrolü uygulamaları Play'de yayınlanabilir, ama kurallar sıkı:

- **AccessibilityService kullanılırsa:** Android 12+ hedefleyen uygulamalar **Permission Declaration
  Form** doldurup Google onayı almalı. Uygulama bir "erişilebilirlik aracı" değilse
  (ebeveyn kontrolü bu kategoriye girer), uygulama içinde **belirgin açıklama (prominent disclosure)
  + açık onay** şart. Bu açıklama sadece gizlilik politikasında olamaz.
- **İzleme (monitoring) işlevi varsa:** Manifest'te `isMonitoringTool` meta-flag'i ve
  `android:value="parental_control"` kategorisi beyan edilmeli (Stalkerware politikası).
- **Kasım 2025 güncellemesi:** AccessibilityService'in "otonom olarak işlem başlatıp planlayıp
  yürütmesi" yasaklandı — engelleme/koruma amacı sorun değil ama dikkatli tasarım gerekir.
- **Aileler politikası:** Hedef kitle çocuksa Families Policy gereklilikleri + doğru gizlilik
  politikası zorunlu.
- **Genel ilke:** Dar API iş görüyorsa dar API kullan (Google'ın resmî duruşu). Bizim için bu,
  mümkün olduğunca Yaklaşım A demektir → onay süreci kolaylaşır.

---

## 4. Riskler ve açık sorular

- OEM farklılıkları (Samsung, Xiaomi vb. agresif pil optimizasyonu Foreground Service'i öldürebilir
  → kullanıcıya pil istisnası rehberi gerekir).
- Çocuğun bypass yöntemleri (güvenli mod, uygulamayı durdurma, saati değiştirme).
- Play onay süreci (özellikle AccessibilityService) birkaç tur sürebilir.
- Gizlilik politikası + Data safety formu doğru doldurulmalı.
- Cihaz-içi mi bulut mu? (Pausify modeli = cihaz-içi, hesapsız → gizlilik + onay avantajı.)

---

## 5. İncelenebilecek hazır kütüphaneler / örnekler

- `expo-app-blocker` (RN/Expo), `zo_app_blocker` (Flutter) — mimariye referans.
- Android resmî: `UsageStatsManager`, `DevicePolicyManager`, Lock Task mode dokümanları.
- Google'ın kendi çözümü: **Family Link** + cihaz-içi "Parental controls" (rakip/referans).

---

*Araştırma tarihi: 2026-12-04. Politika kuralları zamanla değişir; geliştirmeye başlamadan
Play Console politikaları tekrar kontrol edilmeli.*
