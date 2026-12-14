# Mola — Mobil (React Native, ebeveyn + çocuk)

Android + iOS. Tek kod tabanı; **ebeveyn modu** ve **çocuk modu**.
Çocuk modundaki engelleme **native modül** ister (Android: Kotlin / iOS: Swift).

## Bootstrap (bir kez)
```bash
cd mobile
npx create-expo-app@latest . -t expo-template-blank-typescript
npx expo install expo-dev-client
# native modüller için prebuild gerekecek:
# npx expo prebuild
```

## Mimari notu
- Ortak: UI, API istemcisi, durum yönetimi, ebeveyn akışları.
- **Çocuk uygulaması native engelleme:**
  - Android: `UsageStatsManager` + Foreground Service + System Overlay (config plugin + Kotlin modül)
  - iOS: FamilyControls + ManagedSettings + DeviceActivity (Swift; Apple entitlement başvurusu gerekir)
- Expo "bare/prebuild" akışı ile native taraf yönetilir.

## Sonraki adımlar
- [ ] Ebeveyn/çocuk mod ayrımı + eşleştirme (pairing) akışı
- [ ] API istemcisi + oturum
- [ ] Android engelleme native modülü PoC (önce bu)
- [ ] iOS Screen Time modülü (entitlement sonrası)
