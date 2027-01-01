# Mola — Android uygulaması

Çocuğun telefonuna kurulur; ebeveyn ayarları aynı telefonda PIN ile açar ([`KARAR.md`](../docs/KARAR.md)).
Engelleme **native** yazılır (Kotlin). Arayüzün teknolojisi (React Native ya da Kotlin) henüz seçilmedi;
aşağıdaki kurulum React Native seçilirse geçerlidir.

## Bootstrap (bir kez)
```bash
cd mobile
npx create-expo-app@latest . -t expo-template-blank-typescript
npx expo install expo-dev-client
# native modüller için prebuild gerekecek:
# npx expo prebuild
```

## Mimari notu
- Ayarlar ve kurallar telefonda saklanır; sunucu yok.
- **Native engelleme:**
  - `UsageStatsManager` + Foreground Service + System Overlay (config plugin + Kotlin modül)
- Expo "bare/prebuild" akışı ile native taraf yönetilir.

## Sonraki adımlar
- [ ] Engelleme denemesi (önce bu)
- [ ] PIN'li ebeveyn bölümü ve PIN kurtarma yolu
- [ ] Günlük süre, zaman planı, kullanım raporu
