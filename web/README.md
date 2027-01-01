# Mola — Web paneli (React)

> ⚠️ **Ertelendi (2026-12-28).** İlk sürüm tek cihaz ve yalnız Android: [`KARAR.md`](../docs/KARAR.md). Bu belge ertelenen web panelini anlatır.

Ebeveynin kuralları yönettiği, raporları gördüğü web paneli. Engelleme YAPMAZ (web bunu yapamaz).

## Bootstrap (bir kez)
Sürümler hızlı değiştiği için iskeleti kendi CLI'si üretsin:
```bash
cd web
npm create vite@latest . -- --template react-ts
npm install
npm run dev
```

## Sonraki adımlar
- [ ] API istemcisi (`backend` → `/api/...`), ortam değişkeniyle base URL
- [ ] Giriş / ebeveyn oturumu
- [ ] Cihaz & kural yönetimi ekranları
- [ ] Rapor ekranları
