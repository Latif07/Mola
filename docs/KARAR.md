# Kapsam kararı: tek cihaz, yalnız Android

Karar tarihi: 2026-12-28. Bu belge, 2026-12-14 tarihli "çift cihaz + bulut" planının yerine geçer.

## Karar
- Uygulama **yalnız çocuğun Android telefonuna** kurulur. Ebeveyn ayarları aynı telefonda, **PIN** ile açar.
- İlk sürümde hesap, sunucu, web paneli ve iOS **yoktur**.
- Kod yazmadan önce **ebeveyn görüşmesi** yapılır.

## Ne değişiyor?
| Konu | Eski plan | Şimdi |
|---|---|---|
| Cihaz | Ebeveyn + çocuk telefonu | Yalnız çocuğun telefonu |
| Ayarları değiştirmek | Uzaktan, hesapla | Çocuğun telefonunda, PIN'le |
| Veri | Bulutta | Telefonda |
| Platform | Android + iOS + Web | Android |
| `backend/` | İlk sürümün parçası | Ertelendi; kod ve testleri duruyor, silinmedi |
| `web/`, iOS | İlk sürümün parçası | Ertelendi |

## Bu kararın getirdiği sınırlar
- Ebeveyn kuralı uzaktan değiştiremez, kullanımı uzaktan göremez.
- PIN unutulursa kurtarma yolu baştan tasarlanmalı; hesap olmadığı için e-postayla sıfırlama yok.
- Çocuk uygulamayı kaldırabilir ya da izinleri kapatabilir. Ne kadar önlenebildiği engelleme denemesinde görülecek.

## Sıradaki adımlar
1. Ebeveyn görüşmeleri. Sorular ve dokununca çalışan taslak: [`taslak/index.html`](taslak/index.html) (indirip tarayıcıda aç).
2. Android'de engelleme denemesi: uygulama açılınca engel ekranı, günlük süre, yeniden başlatma sonrası.
3. Görüşmelere göre ekranları kesinleştirmek.

## Hâlâ açık
- Teknoloji: yalnız Android olunca React Native şart değil; Kotlin de seçenek. Engelleme denemesinden önce seçilecek.
- Çocuğun yaşı, telefon mu tablet mi.
- AccessibilityService kullanılacak mı (Play onayı ister).
