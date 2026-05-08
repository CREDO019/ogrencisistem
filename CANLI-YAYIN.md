# Canli Yayin Rehberi

Bu proje Docker + Caddy ile HTTPS arkasinda yayinlanacak sekilde hazirlandi.

## 1. Sunucu On Kosullari

- Linux sunucu
- Docker
- Docker Compose Plugin
- Alan adi DNS kaydi:
  - `ogrencisistem.com`
  - `www.ogrencisistem.com`
  ikisi de sunucu IP'sine bakmali
- 80 ve 443 portlari acik olmali

## 2. Gizli Ayarlar

Ornek dosyayi kopyalayin:

```bash
cp .env.production.example .env.production
```

Ardindan su alanlari gercek degerlerle doldurun:

- `ConnectionStrings__DefaultConnection`
- `Site__Domain`
- `Site__BaseUrl`
- `Jwt__Secret`
- `Smtp__*`

## 3. Canliya Alma

```bash
docker compose -f docker-compose.production.yml up -d --build
```

## 4. Log Kontrolu

```bash
docker compose -f docker-compose.production.yml logs -f app
docker compose -f docker-compose.production.yml logs -f caddy
```

## 5. Saglik Kontrolu

Uygulama:

```bash
curl https://ogrencisistem.com/health
```

Beklenen cevap:

```json
{"status":"ok","app":"OgrenciDersYonetim","environment":"Production"}
```

## 6. Kalici Dosyalar

Sunucuya yuklenen dosyalar burada tutulur:

- `storage/images`
- `storage/docs`

Bu klasorleri silmeyin.

## 7. Veritabani

Varsayilan olarak:

```env
Database__ApplyMigrationsOnStartup=true
```

Bu aciksa container ilk acilista migration uygular.

Eger migration'i manuel yonetmek istiyorsaniz:

```env
Database__ApplyMigrationsOnStartup=false
```

Sonra ayri olarak:

```bash
docker compose -f docker-compose.production.yml run --rm app dotnet ef database update
```

## 8. Guncelleme

```bash
git pull
docker compose -f docker-compose.production.yml up -d --build
```

## 9. Kritik Notlar

- `appsettings.Development.json` icindeki gelistirme verilerini canlida kullanmayin.
- Canli ayarlar `.env.production` ile verilmeli.
- Uygulama production modda `https` ve `Site:Domain` kontrolu yapar.
- Reverse proxy olarak Caddy kullanildigi icin SSL sertifikasi otomatik alinir.
