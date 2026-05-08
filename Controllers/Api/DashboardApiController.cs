using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.ApiDtos;

namespace OgrenciDersYonetim.Controllers.Api;

[Route("api/dashboard")]
public class DashboardApiController : ApiBaseController
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public DashboardApiController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env     = env;
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboard()
    {
        var rol = GetRol();

        if (rol == UserRoles.Admin || rol == UserRoles.ProjeAdmin)
            return await AdminDashboard();

        if (rol == UserRoles.Ogretmen)
            return await OgretmenDashboard();

        if (rol == UserRoles.Ogrenci)
            return await OgrenciDashboard();

        return Forbid();
    }

    private async Task<IActionResult> AdminDashboard()
    {
        var userId = GetUserId();
        if (!userId.HasValue)
            return Unauthorized(ApiResponse<AdminDashboardDto>.Fail("Yetkisiz erişim."));
        var isProjectAdmin = IsProjectAdmin();
        try
        {
            var dto = new AdminDashboardDto
            {
                KullaniciAdi       = User.Identity?.Name ?? string.Empty,
                ToplamBolum        = isProjectAdmin ? await _context.Bolumler.CountAsync() : await _context.Bolumler.CountAsync(x => x.KullaniciId == userId.Value),
                ToplamSube         = isProjectAdmin ? await _context.Subeler.CountAsync() : await _context.Subeler.CountAsync(x => x.KullaniciId == userId.Value),
                ToplamOgrenci      = isProjectAdmin ? await _context.Ogrenciler.CountAsync() : await _context.Ogrenciler.CountAsync(x => x.KullaniciId == userId.Value),
                ToplamOgretmen     = isProjectAdmin ? await _context.Ogretmenler.CountAsync() : await _context.Ogretmenler.CountAsync(x => x.KullaniciId == userId.Value),
                ToplamDers         = isProjectAdmin ? await _context.Dersler.CountAsync() : await _context.Dersler.CountAsync(x => x.KullaniciId == userId.Value),
                ToplamDersAcilimi  = isProjectAdmin ? await _context.DersAcilimlari.CountAsync() : await _context.DersAcilimlari.CountAsync(x => x.KullaniciId == userId.Value),
                ToplamNot          = isProjectAdmin ? await _context.Notlar.CountAsync() : await _context.Notlar.CountAsync(x => x.KullaniciId == userId.Value),
                ToplamOgrenciAtama = isProjectAdmin ? await _context.OgrenciDersler.CountAsync() : await _context.OgrenciDersler.CountAsync(x => x.Ogrenci.KullaniciId == userId.Value),
                ToplamOgretmenAtama= isProjectAdmin ? await _context.DersAcilimlari.CountAsync(x => x.OgretmenId != null) : await _context.DersAcilimlari.CountAsync(x => x.KullaniciId == userId.Value && x.OgretmenId != null)
            };
            return Ok(ApiResponse<AdminDashboardDto>.Ok(dto));
        }
        catch (Microsoft.Data.SqlClient.SqlException) when (_env.IsDevelopment())
        {
            return Ok(ApiResponse<AdminDashboardDto>.Ok(new AdminDashboardDto
            {
                KullaniciAdi        = User.Identity?.Name ?? "admin",
                ToplamBolum         = 4,
                ToplamSube          = 12,
                ToplamOgrenci       = 248,
                ToplamOgretmen      = 18,
                ToplamDers          = 32,
                ToplamDersAcilimi   = 45,
                ToplamNot           = 1240,
                ToplamOgrenciAtama  = 890,
                ToplamOgretmenAtama = 45
            }));
        }
    }

    private static OgretmenDashboardDto DemoOgretmenData() => new()
    {
        OgretmenAdiSoyadi = "Demo Öğretmen",
        Bolum             = "Bilgisayar Mühendisliği",
        ToplamDers        = 3,
        ToplamOgrenci     = 85,
        ToplamNot         = 210,
        ToplamYoklama     = 420,
        Dersler = new List<DersOzetDto>
        {
            new() { DersAcilimiId=1, DersKodu="CS101", DersAdi="Algoritma",      SubeBilgisi="BM/1-A", OgrenciSayisi=32 },
            new() { DersAcilimiId=2, DersKodu="CS201", DersAdi="Veri Yapıları",  SubeBilgisi="BM/2-B", OgrenciSayisi=28 },
            new() { DersAcilimiId=3, DersKodu="CS301", DersAdi="Veritabanı",     SubeBilgisi="BM/3-A", OgrenciSayisi=25 },
        }
    };

    private async Task<IActionResult> OgretmenDashboard()
    {
        var ogretmenId = GetBagliOgretmenId();

        // Dev modunda ID yoksa veya SqlException → demo veri dön
        if (!ogretmenId.HasValue)
            return _env.IsDevelopment()
                ? Ok(ApiResponse<OgretmenDashboardDto>.Ok(DemoOgretmenData()))
                : Forbid();
        try
        {
            var ogretmen = await _context.Ogretmenler
                .Include(x => x.Bolum).AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == ogretmenId.Value);
            if (ogretmen is null) return NotFound();

            var acilimIds = await _context.DersAcilimlari
                .Where(x => x.OgretmenId == ogretmenId.Value).Select(x => x.Id).ToListAsync();

            var toplamOgrenci = await _context.OgrenciDersler
                .Where(x => acilimIds.Contains(x.DersAcilimiId))
                .Select(x => x.OgrenciId).Distinct().CountAsync();

            var ogrenciSayilari = await _context.OgrenciDersler
                .Where(x => acilimIds.Contains(x.DersAcilimiId))
                .GroupBy(x => x.DersAcilimiId)
                .Select(x => new { x.Key, Count = x.Select(y => y.OgrenciId).Distinct().Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);

            var acilimlar = await _context.DersAcilimlari
                .Where(x => x.OgretmenId == ogretmenId.Value)
                .OrderBy(x => x.Ders.DersKodu)
                .Select(x => new DersOzetDto
                {
                    DersAcilimiId = x.Id,
                    DersKodu      = x.Ders.DersKodu,
                    DersAdi       = x.Ders.DersAdi,
                    SubeBilgisi   = x.Sube != null
                        ? x.Sube.Bolum.Ad + " / " + x.Sube.SinifSeviyesi + "-" + x.Sube.SubeKodu : "-",
                }).ToListAsync();

            foreach (var d in acilimlar)
                d.OgrenciSayisi = ogrenciSayilari.GetValueOrDefault(d.DersAcilimiId);

            return Ok(ApiResponse<OgretmenDashboardDto>.Ok(new OgretmenDashboardDto
            {
                OgretmenAdiSoyadi = ogretmen.TamAd,
                ProfilFotografUrl = ogretmen.ProfilFotografUrl,
                Bolum             = ogretmen.Bolum?.Ad,
                ToplamDers        = acilimIds.Count,
                ToplamOgrenci     = toplamOgrenci,
                ToplamNot         = await _context.Notlar.CountAsync(x => acilimIds.Contains(x.DersAcilimiId)),
                ToplamYoklama     = await _context.Devamsizliklar.CountAsync(x => acilimIds.Contains(x.DersAcilimiId)),
                Dersler           = acilimlar
            }));
        }
        catch (Microsoft.Data.SqlClient.SqlException) when (_env.IsDevelopment())
        {
            return Ok(ApiResponse<OgretmenDashboardDto>.Ok(DemoOgretmenData()));
        }
    }

    private static OgrenciDashboardDto DemoOgrenciData() => new()
    {
        OgrenciAdiSoyadi  = "Demo Öğrenci",
        Bolum             = "Bilgisayar Mühendisliği",
        Sinif             = 3,
        SubeKodu          = "A",
        ToplamDers        = 4,
        GecenDers         = 3,
        GenelOrtalama     = 72.5,
        ToplamYoklama     = 48,
        DevamsizlikSayisi = 4,
        Dersler = new List<DersOzetDto>
        {
            new() { DersAcilimiId=1, DersKodu="CS101", DersAdi="Algoritma",     SubeBilgisi="BM/3-A", HarfNotu="BB", Ortalama=78, GectiMi=true,  ToplamYoklama=14, DevamsizlikSayisi=1 },
            new() { DersAcilimiId=2, DersKodu="CS201", DersAdi="Veri Yapıları", SubeBilgisi="BM/3-A", HarfNotu="CB", Ortalama=65, GectiMi=true,  ToplamYoklama=14, DevamsizlikSayisi=2 },
            new() { DersAcilimiId=3, DersKodu="CS301", DersAdi="Veritabanı",    SubeBilgisi="BM/3-A", HarfNotu="AA", Ortalama=90, GectiMi=true,  ToplamYoklama=14, DevamsizlikSayisi=0 },
            new() { DersAcilimiId=4, DersKodu="CS401", DersAdi="Ağ Sistemleri", SubeBilgisi="BM/3-A", HarfNotu="FF", Ortalama=35, GectiMi=false, ToplamYoklama=6,  DevamsizlikSayisi=1 },
        }
    };

    private async Task<IActionResult> OgrenciDashboard()
    {
        var ogrenciId = GetBagliOgrenciId();

        // Dev modunda ID yoksa demo veri dön
        if (!ogrenciId.HasValue)
            return _env.IsDevelopment()
                ? Ok(ApiResponse<OgrenciDashboardDto>.Ok(DemoOgrenciData()))
                : Forbid();
        try
        {
            var ogrenci = await _context.Ogrenciler
                .Include(x => x.Sube).ThenInclude(x => x!.Bolum)
                .AsNoTracking().FirstOrDefaultAsync(x => x.Id == ogrenciId.Value);
            if (ogrenci is null) return NotFound();

            var notlar = await _context.Notlar
                .Where(x => x.OgrenciId == ogrenciId.Value && x.DersAcilimi.NotlarYayinlandiMi)
                .Include(x => x.DersAcilimi).ThenInclude(x => x.Ders)
                .ToListAsync();

            var yoklamaMap = await _context.Devamsizliklar
                .Where(x => x.OgrenciId == ogrenciId.Value)
                .GroupBy(x => x.DersAcilimiId)
                .Select(x => new { x.Key, Toplam = x.Count(), Devamsiz = x.Count(y => !y.KatildiMi) })
                .ToDictionaryAsync(x => x.Key, x => new { x.Toplam, x.Devamsiz });

            var dersKayitlari = await _context.OgrenciDersler
                .Where(x => x.OgrenciId == ogrenciId.Value)
                .OrderBy(x => x.DersAcilimi.Ders.DersKodu)
                .Select(x => new DersOzetDto
                {
                    DersAcilimiId     = x.DersAcilimiId,
                    DersKodu          = x.DersAcilimi.Ders.DersKodu,
                    DersAdi           = x.DersAcilimi.Ders.DersAdi,
                    OgretmenAdiSoyadi = x.DersAcilimi.Ogretmen != null
                        ? x.DersAcilimi.Ogretmen.Ad + " " + x.DersAcilimi.Ogretmen.Soyad : "-",
                    SubeBilgisi       = x.DersAcilimi.Sube != null
                        ? x.DersAcilimi.Sube.Bolum.Ad + " / " + x.DersAcilimi.Sube.SinifSeviyesi + "-" + x.DersAcilimi.Sube.SubeKodu : "-",
                }).ToListAsync();

            foreach (var d in dersKayitlari)
            {
                var not = notlar.FirstOrDefault(n => n.DersAcilimiId == d.DersAcilimiId);
                d.Ortalama           = not?.Ortalama;
                d.HarfNotu           = not?.HarfNotu;
                d.GectiMi            = not?.GectiMi;
                d.ToplamYoklama      = yoklamaMap.GetValueOrDefault(d.DersAcilimiId)?.Toplam ?? 0;
                d.DevamsizlikSayisi  = yoklamaMap.GetValueOrDefault(d.DersAcilimiId)?.Devamsiz ?? 0;
            }

            return Ok(ApiResponse<OgrenciDashboardDto>.Ok(new OgrenciDashboardDto
            {
                OgrenciAdiSoyadi  = ogrenci.Ad + " " + ogrenci.Soyad,
                ProfilFotografUrl = ogrenci.ProfilFotografUrl,
                Bolum             = ogrenci.Sube?.Bolum.Ad ?? ogrenci.Bolum,
                Sinif             = ogrenci.Sube?.SinifSeviyesi ?? ogrenci.Sinif,
                SubeKodu          = ogrenci.Sube?.SubeKodu ?? string.Empty,
                ToplamDers        = dersKayitlari.Count,
                GecenDers         = notlar.Count(x => x.GectiMi),
                GenelOrtalama     = notlar.Count == 0 ? 0 : Math.Round(notlar.Average(x => x.Ortalama), 2),
                ToplamYoklama     = yoklamaMap.Values.Sum(x => x.Toplam),
                DevamsizlikSayisi = yoklamaMap.Values.Sum(x => x.Devamsiz),
                Dersler           = dersKayitlari
            }));
        }
        catch (Microsoft.Data.SqlClient.SqlException) when (_env.IsDevelopment())
        {
            return Ok(ApiResponse<OgrenciDashboardDto>.Ok(new OgrenciDashboardDto
            {
                OgrenciAdiSoyadi  = "Demo Öğrenci",
                Bolum             = "Bilgisayar Mühendisliği",
                Sinif             = 3,
                SubeKodu          = "A",
                ToplamDers        = 4,
                GecenDers         = 3,
                GenelOrtalama     = 72.5,
                ToplamYoklama     = 48,
                DevamsizlikSayisi = 4,
                Dersler = new List<DersOzetDto>
                {
                    new() { DersKodu="CS101", DersAdi="Algoritma",    HarfNotu="BB", Ortalama=78, GectiMi=true,  ToplamYoklama=14, DevamsizlikSayisi=1 },
                    new() { DersKodu="CS201", DersAdi="Veri Yapıları",HarfNotu="CB", Ortalama=65, GectiMi=true,  ToplamYoklama=14, DevamsizlikSayisi=2 },
                    new() { DersKodu="CS301", DersAdi="Veritabanı",   HarfNotu="AA", Ortalama=90, GectiMi=true,  ToplamYoklama=14, DevamsizlikSayisi=0 },
                    new() { DersKodu="CS401", DersAdi="Ağ Sistemleri", HarfNotu="FF", Ortalama=35, GectiMi=false, ToplamYoklama=6,  DevamsizlikSayisi=1 },
                }
            }));
        }
    }
}
