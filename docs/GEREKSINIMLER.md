# Gereksinim Analizi (ŞABLON — birlikte dolduracağız)

> Kod yazmadan önce bu belgeyi netleştirmek istiyoruz. Aşağıdaki sorular açık kaldıkça MVP kapsamı
> dondurulmayacak.

## 1. Hedef / kullanım senaryosu
- [ ] Kim kullanacak? (kendi çocuğumuz / genel pazar / her ikisi)
- [ ] Tek cihaz mı (çocuğun telefonunda ebeveyn PIN'i) yoksa çift cihaz mı (ebeveyn + çocuk)?
- [ ] Çocuğun yaşı / cihaz tipi (telefon / tablet)?

## 2. Çekirdek özellikler (MVP)
- [ ] Uygulama engelleme
- [ ] Günlük ekran süresi limiti
- [ ] Zaman planı (yatma/okul saati)
- [ ] Odak oturumu
- [ ] PIN korumalı ebeveyn modu
- [ ] Kullanım raporu

## 3. Kapsam dışı (ilk sürümde YOK)
- [ ] Web/içerik filtresi
- [ ] Konum / geofencing
- [ ] Uzaktan yönetim / bulut
- [ ] Bypass (kaldırma) koruması

## 4. Teknik kararlar
- [ ] Teknoloji: Kotlin+Compose / Flutter / RN
- [ ] Veri nerede durur: cihaz-içi (hesapsız) / bulut
- [ ] AccessibilityService kullanılacak mı? (Play onayı maliyeti)
- [ ] Min SDK / hedef SDK

## 5. Gizlilik & yayın
- [ ] Gizlilik politikası
- [ ] Play Data safety formu
- [ ] Monitoring/parental_control beyanı

---
*Doldurdukça `README.md` yol haritası güncellenecek.*
