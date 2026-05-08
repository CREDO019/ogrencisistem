# Ogrenci Ders Yonetim Sistemi

ASP.NET Core MVC ve Entity Framework Core kullanilarak gelistirilmis, admin, ogretmen ve ogrenci rolleri iceren ogrenci bilgi ve ders yonetim sistemi.

## Ozellikler

- Rol bazli kimlik dogrulama ve yetkilendirme
- Admin paneli uzerinden bolum, sube, ogretmen, ogrenci ve ders yonetimi
- Ogretmen paneli uzerinden not, devamsizlik ve haftalik ders notu yonetimi
- Ogrenci paneli uzerinden ders, not ve devamsizlik goruntuleme
- Sifre sifirlama akisi
- Profil fotografi ve ders notu dosya yukleme

## Teknoloji Seti

- .NET 9
- ASP.NET Core MVC
- Entity Framework Core 9
- Microsoft SQL Server
- Cookie Authentication
- Session bazli rol yonetimi
- SMTP tabanli e-posta gonderimi

## Mimari Yapi

- `Controllers/`: HTTP istekleri ve role bazli akislari yonetir
- `Services/`: is kurallari, sifreleme, e-posta, dosya kaydetme ve not hesaplama servisleri
- `Data/`: `AppDbContext`, statik veri ve EF Core baglantilari
- `Models/Entities/`: domain varliklari
- `Models/ViewModels/`: form ve ekran modelleri
- `Filters/`: oturum dogrulama filtreleri
- `Helpers/`: rol, oturum ve parola politikasi yardimcilari
- `Views/`: Razor gorunumleri

## Kurulum

1. Bu repoyu klonlayin.
2. SQL Server uzerinde bos bir veritabani olusturun.
3. `appsettings.Development.example.json` dosyasini referans alip kendi makinenizde
   `appsettings.Development.json` olusturun ve veritabani baglantinizi oraya yazin.
4. Gerekirse `appsettings.Production.json` icindeki placeholder alanlari kendi sunucu ortaminiza gore guncelleyin.
5. Veritabani semasini olusturmak icin `OgrenciDersYonetim.sql` dosyasini calistirin
   veya EF Core migration altyapisini kullanin.
6. Uygulamayi calistirin.

## Ornek Dosyalar

- `seeded-students.example.csv`: guvenli ornek ogrenci import verisi
- `OgrenciDersYonetim.sql`: veritabani sema scripti

## Guvenlik Notu

Bu repo public paylasim icin temizlenmistir:

- canli/veri tabani sifreleri dahil edilmemistir
- local `appsettings.Development.json` dosyasi repoya dahil edilmez
- user-upload klasorleri repodan haric tutulmustur
- gercek ogrenci/ogretmen gorselleri ve dokumanlari cikarilmistir
- demo ortama ozel reset/seed araclari repoya dahil edilmemistir
