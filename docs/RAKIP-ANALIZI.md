# Rakip Analizi & Özellik Fikirleri

Araştırma tarihi: 2026-12-04. Amaç: Pausii/Pausify benzeri uygulamaların ne sunduğunu görmek ve
"mola"ya neler ekleyebileceğimizin listesini çıkarmak.

---

## 1. Rakip haritası

İki ayrı kategori var; biz ikisinin kesişimindeyiz.

### A) "Focus / app blocker" (bireysel + hafif ebeveyn modu) — BİZE EN YAKIN
| Uygulama | Öne çıkanlar |
|---|---|
| **Pausify** (Android) | Günlük uygulama limitleri, plan bazlı engelleme (çalışma/akşam/yatma), iptal edilemeyen odak oturumu, Material 3 + dark mode, 6 haneli PIN'li ebeveyn modu, başarısız PIN'de kademeli kilit (5→5dk, 10→30dk, 20→60dk), %100 çevrimdışı/hesapsız |
| **AppBlock** | Zamana/konuma/Wi-Fi'ye göre plan, uygulama açılış sayısı limiti, allowlist modu, strict mode, kategori analizleri |
| **Stay Focused / Refocus / Breaktime / Pausa** | Strict mode (PIN/NFC/QR/rastgele metin/bekleme süresiyle kaldırma), günlük/haftalık/aylık analiz, streak, "travel mode", asimetrik değişiklik (gevşetme gecikmeli, sıkılaştırma anında) |

### B) "Full ebeveyn kontrolü" (bulut + izleme) — DAHA AĞIR
| Uygulama | Öne çıkanlar |
|---|---|
| **Google Family Link** | Android'e gömülü, güçlü uygulama limiti/engelleme, iletişim kontrolleri, ücretsiz; içerik izleme YOK |
| **Qustodio** | En geniş filtre (site/uygulama/oyun/kategori) + detaylı raporlama, konum + Panik Butonu, ücretsiz katman + abonelik |
| **Bark** | "Süper gücü" içerik izleme — çocuğun uygulama içinde ne yaptığını AI ile tarar (zorbalık/kendine zarar/avcı uyarıları), konum (sürüş, check-in) |
| **Aura** | Uygulama/site engelleme, "Pause the Internet", klinik psikologlarla geliştirilen iyi-oluş araçları |
| **Mobicip / FamiSafe** | Web filtresi (whitelist modu), sosyal medya uyarıları, geofencing; FamiSafe'de tek yönlü ses/ekran görüntüsü (müdahaleci) |

**Konumlanma önerisi:** A kategorisi + sade ebeveyn modu, **gizlilik öncelikli (cihaz-içi/hesapsız)**,
**Türkçe-öncelikli**. Bark/Qustodio gibi izleme-ağırlıklı, bulut-bağımlı yola GİRMEYELİM (hem gizlilik
hem Play politikası hem maliyet açısından ağır).

---

## 2. Neler ekleyebiliriz? (özellik backlog'u)

Öncelik: **P0 = MVP**, **P1 = yakın sonrası**, **P2 = ileride / opsiyonel**.

### Engelleme & limitler
- [P0] Seçili uygulamaları engelleme
- [P0] Uygulama başına günlük süre limiti
- [P0] Plan bazlı engelleme (yatma / okul / ders saati)
- [P0] Odak oturumu (iptal edilemeyen seçeneğiyle)
- [P1] Toplam günlük cihaz limiti
- [P1] Uygulama **açılış sayısı** limiti (kaç kez açıldı)
- [P1] Allowlist modu (sadece izinli uygulamalar çalışsın)
- [P1] "Şimdi mola ver" / anında duraklatma
- [P2] Web/içerik filtresi (özel tarayıcı veya VPN ile)
- [P2] Kategori bazlı filtre

### Zorlama & bypass koruması
- [P0] PIN korumalı ebeveyn modu
- [P1] Başarısız PIN'de kademeli kilit
- [P1] Strict mode (kaldırmayı zorlaştır: bekleme süresi / NFC / QR / rastgele metin)
- [P1] Asimetrik değişiklik (limit gevşetme gecikmeli, sıkılaştırma anında)
- [P1] Yeniden başlatmada kalıcılık (BootReceiver)
- [P2] Kaldırma/force-stop koruması (AccessibilityService veya Device Admin)
- [P2] Saat/tarih değiştirme (tamper) koruması
- [P2] Güvenli mod (safe mode) bypass azaltma

### Bağlama duyarlılık
- [P2] Konum/Wi-Fi'ye göre otomatik etkinleşme (okulda engelle, evde aç)
- [P2] Travel mode (evden uzaktayken aç)
- [P2] Geofencing

### İçgörü & raporlama
- [P1] Kullanım raporu (günlük/haftalık/aylık)
- [P1] Uygulama bazında dağılım + açılış sayıları
- [P2] Streak / hedef / basit oyunlaştırma
- [P2] Ebeveyne özet bildirim/e-posta

### Motivasyon & iyi-oluş (farklılaşma alanı)
- [P1] Sakin "şimdi olmaz" engel ekranı (Pausify tarzı)
- [P2] Açmadan önce nefes/düşünme ekranı (bekleme + niyet sorusu)
- [P2] Görev tamamlayarak süre kazanma (ödül mekaniği)
- [P2] Kısa iyi-oluş ipuçları

### Platform & UX
- [P0] Material 3 + dark mode
- [P0] OEM pil optimizasyonu onboarding rehberi (Samsung/Xiaomi servisi öldürmesin)
- [P1] Çoklu dil (TR/EN)
- [P2] Ana ekran widget'ı / hızlı ayar (quick tile)

### Çoklu cihaz / ebeveyn-çocuk (bulut gerektirir — büyük karar)
- [P2] Ayrı ebeveyn uygulaması + uzaktan kontrol
- [P2] Çoklu çocuk / çoklu cihaz paneli
- [P2] Uzaktan limit değiştirme

### Bilinçli olarak DIŞARIDA bıraktıklarımız (ilk sürüm)
- Sosyal medya içerik izleme / AI uyarıları (Bark modeli) — gizlilik + politika + maliyet yükü çok.
- Konum takibi / panik butonu — ayrı bir ürün; sonraya.

---

## 3. MVP için öneri (tartışmaya açık)

**P0 kümesi** = Pausify'ın yaptığının sade bir Türkçe karşılığı + gizlilik öncelikli.
Bu, hem teknik olarak ulaşılabilir (UsageStats + Foreground Service + Overlay) hem de Play onayı
açısından en az riskli yol. P1/P2 özellikleri gereksinimler netleşince seçeriz.
