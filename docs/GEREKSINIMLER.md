# Gereksinim Analizi (ŞABLON — birlikte dolduracağız)

> Kod yazmadan önce bu belgeyi netleştirmek istiyoruz. Aşağıdaki sorular açık kaldıkça MVP kapsamı
> dondurulmayacak.

## 1. Hedef / kullanım senaryosu
- [ ] Kim kullanacak? (kendi çocuğumuz / genel pazar / her ikisi)
- [x] Tek cihaz: çocuğun telefonunda ebeveyn PIN'i (`KARAR.md`, 2026-12-28)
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
- [x] Uzaktan yönetim / bulut
- [x] Web paneli ve iOS
- [ ] Bypass (kaldırma) koruması

## 4. Teknik kararlar
- [x] Platform: yalnız Android
- [ ] Teknoloji: Kotlin+Compose / Flutter / RN
- [x] Veri nerede durur: telefonda, hesapsız
- [ ] AccessibilityService kullanılacak mı? (Play onayı maliyeti)
- [ ] Min SDK / hedef SDK

## 5. Gizlilik & yayın
- [ ] Gizlilik politikası
- [ ] Play Data safety formu
- [ ] Monitoring/parental_control beyanı

---
*Doldurdukça `README.md` yol haritası güncellenecek.*
