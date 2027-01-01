# Tasarım Önerisi v1 — Veri Modeli · Eşleştirme · Kimlik

> ⚠️ **Ertelendi (2026-12-28).** İlk sürüm tek cihaz ve yalnız Android: [`KARAR.md`](KARAR.md). Bu belge ertelenen sunucu ve eşleştirme tasarımını anlatır.

Tarih: 2026-12-15. Amaç: kod yazmadan önce üç temel konuda net karar.
Aşağıdakiler **öneri**; onayladıkça EF Core entity'lerine ve migration'a geçeceğiz.

---

## 1. Veri modeli (öneri)

Bir **ebeveyn hesabı** = bir "aile". Hesabın altında çocuklar, her çocuğun altında cihaz(lar)
ve kurallar var.

```
Account (ebeveyn)
  └─* Child (çocuk)
        ├─* Device (çocuğun cihazı: Android/iOS)
        │     └─* DeviceApp (cihazdaki uygulamalar — kural seçimi için)
        ├─* Rule (engelleme/limit/plan kuralları)
        └─* UsageReport (günlük kullanım özeti)
```

### Entity'ler (MVP)
| Entity | Alanlar (taslak) |
|---|---|
| **Account** | Id, Email, (kimlik için parola/harici — bkz. §3), DisplayName, CreatedAt |
| **Child** | Id, AccountId, Name, AvatarColor?, CreatedAt |
| **Device** | Id, ChildId, Platform (Android/iOS), DeviceName, PushToken?, LastSeenAt, Status, CreatedAt |
| **DeviceApp** | Id, DeviceId, AppId (package/bundle), Label, IsSystem |
| **Rule** | Id, ChildId, Type (BlockApp / DailyLimit / Schedule / Focus), TargetAppId?, ConfigJson, Enabled, CreatedAt |
| **UsageReport** | Id, ChildId, DeviceId, Date, AppId, UsageSeconds, Opens |

> **Rule.ConfigJson** örnekleri:
> - DailyLimit → `{ "appId": "com.instagram", "minutes": 60 }`
> - Schedule → `{ "days": ["Mon".."Fri"], "start": "22:00", "end": "07:00", "scope": "all" }`
> - Focus → `{ "minutes": 50, "cancelable": false }`
>
> Not: İstersen Rule'u tek tabloda ConfigJson ile esnek tutarız; ya da her tip için ayrı tablo
> (AppLimit, ScheduleBlock, FocusSession) — daha katı ama daha çok tablo. **Öneri: tek Rule + ConfigJson** (MVP'de esneklik).

---

## 2. Eşleştirme (pairing) akışı (öneri)

Ebeveyn panelden çocuk cihazını bağlar:

1. Ebeveyn hesabını açar → bir **Child** ekler.
2. O çocuk için **kısa ömürlü eşleştirme kodu** (6 hane) + **QR** üretilir (backend: `PairingCode{ Code, ChildId, ExpiresAt~10dk, Used }`).
3. Çocuğun cihazına uygulama kurulur → **kodu girer / QR okutur** → cihaz API'ye `redeem` çağrısı yapar.
4. Backend `Device` kaydı oluşturur, çocuğa bağlar ve cihaza **uzun ömürlü cihaz token'ı** verir (iptal edilebilir).
5. Çocuk cihazı native izinleri ister (Android: UsageStats/Overlay; iOS: Screen Time yetkisi).
6. Cihaz bundan sonra kuralları çeker, kullanım raporunu gönderir — hep cihaz token'ıyla.

> **Öneri:** QR + 6 haneli kod birlikte (telefonla okutmak kolay, kod yedek). Kod tek kullanımlık ve 10 dk geçerli.

---

## 3. Kimlik (öneri)

İki ayrı kimlik var:

- **Ebeveyn kimliği** → **ASP.NET Core Identity + JWT** (access + refresh token). Senin stack'ine
  en yakını; parola politikası, e-posta doğrulama hazır gelir. İleride Google/Apple ile giriş eklenebilir
  (Apple'ın App Store kuralı: başka sosyal giriş varsa "Sign in with Apple" de gerekir).
- **Cihaz kimliği** → ebeveyn JWT'si DEĞİL. Her `Device` için ayrı, iptal edilebilir **cihaz token'ı**.
  Böylece bir cihaz kaybolursa sadece o token iptal edilir.

> **Öneri:** MVP'de ebeveyn için ASP.NET Core Identity (e-posta+parola) + JWT; harici giriş sonraya.

---

## Onayını beklediğim 3 karar
1. **Rule modeli:** tek tablo + ConfigJson (önerilen) mi, tip başına ayrı tablo mu?
2. **Pairing:** QR + 6 haneli kod (önerilen) mi, sadece kod mu?
3. **Kimlik:** ASP.NET Core Identity + JWT (önerilen) mi, baştan Google/Apple girişi mi?

Ayrıca varsayıyorum (itirazın olmazsa böyle gider):
- Tek ebeveyn hesabı, çok çocuk, çocuk başına çok cihaz (çoklu ebeveyn/paylaşım sonraya).
- Çocuk cihazı başına tek çocuk.

Bunlar netleşince: `backend/`'de entity'ler + `DbContext` + ilk EF Core migration.
