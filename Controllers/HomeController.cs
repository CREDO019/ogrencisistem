using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Filters;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.ViewModels;

namespace OgrenciDersYonetim.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return RedirectToAction("Login", "Account");
    }

    [AllowAnonymous]
    public IActionResult About()
    {
        return RedirectToAction("Login", "Account");
    }

    [AllowAnonymous]
    public IActionResult Contact()
    {
        return RedirectToAction("Login", "Account");
    }

    [AllowAnonymous]
    public IActionResult Kvkk()
    {
        return View();
    }

    [Authorize]
    [SessionAuthorize]
    public IActionResult Dashboard()
    {
        var rol = HttpContext.Session.GetString(SessionKeys.Rol);

        return rol switch
        {
            UserRoles.ProjeAdmin => RedirectToAction(nameof(AdminDashboard)),
            UserRoles.Admin => RedirectToAction(nameof(AdminDashboard)),
            UserRoles.Ogretmen => RedirectToAction(nameof(TeacherDashboard)),
            UserRoles.Ogrenci => RedirectToAction(nameof(StudentDashboard)),
            _ => RedirectToAction(nameof(AccessDenied))
        };
    }

    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.ProjeAdmin)]
    [SessionAuthorize]
    public async Task<IActionResult> AdminDashboard()
    {
        var userId = HttpContext.Session.GetInt32(SessionKeys.UserId);
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();
        var currentUniversiteId = await _context.Kullanicilar
            .Where(x => x.Id == userId.Value)
            .Select(x => x.UniversiteId)
            .FirstOrDefaultAsync();

        var model = new DashboardViewModel
        {
            KullaniciAdi = HttpContext.Session.GetString(SessionKeys.AdSoyad)
                          ?? HttpContext.Session.GetString(SessionKeys.UserName)
                          ?? string.Empty,
            Rol = (HttpContext.Session.GetString(SessionKeys.Rol) ?? string.Empty).ToDisplayRole(),
            ToplamUniversite = isProjectAdmin
                ? await _context.Universiteler.CountAsync()
                : currentUniversiteId.HasValue ? 1 : 0,
            ToplamFakulte = isProjectAdmin
                ? await _context.Fakulteler.CountAsync()
                : currentUniversiteId.HasValue
                    ? await _context.Fakulteler.CountAsync(x => x.UniversiteId == currentUniversiteId.Value)
                    : 0,
            ToplamBolum = isProjectAdmin
                ? await _context.Bolumler.CountAsync()
                : await _context.Bolumler.CountAsync(x => x.KullaniciId == userId.Value),
            ToplamSube = isProjectAdmin
                ? await _context.Subeler.CountAsync()
                : await _context.Subeler.CountAsync(x => x.KullaniciId == userId.Value),
            ToplamOgrenci = isProjectAdmin
                ? await _context.Ogrenciler.CountAsync()
                : await _context.Ogrenciler.CountAsync(x => x.KullaniciId == userId.Value),
            ToplamOgretmen = isProjectAdmin
                ? await _context.Ogretmenler.CountAsync()
                : await _context.Ogretmenler.CountAsync(x => x.KullaniciId == userId.Value),
            ToplamDers = isProjectAdmin
                ? await _context.Dersler.CountAsync()
                : await _context.Dersler.CountAsync(x => x.KullaniciId == userId.Value),
            ToplamDersAcilimi = isProjectAdmin
                ? await _context.DersAcilimlari.CountAsync()
                : await _context.DersAcilimlari.CountAsync(x => x.KullaniciId == userId.Value),
            ToplamNot = isProjectAdmin
                ? await _context.Notlar.CountAsync()
                : await _context.Notlar.CountAsync(x => x.KullaniciId == userId.Value),
            ToplamOgrenciAtama = isProjectAdmin
                ? await _context.OgrenciDersler.CountAsync()
                : await _context.OgrenciDersler.CountAsync(x => x.Ogrenci.KullaniciId == userId.Value),
            ToplamOgretmenAtama = isProjectAdmin
                ? await _context.DersAcilimlari.CountAsync(x => x.OgretmenId != null)
                : await _context.DersAcilimlari.CountAsync(x => x.KullaniciId == userId.Value && x.OgretmenId != null)
        };

        return View(model);
    }

    [Authorize(Roles = UserRoles.Ogretmen)]
    [SessionAuthorize]
    public async Task<IActionResult> TeacherDashboard()
    {
        var ogretmenId = HttpContext.Session.GetInt32(SessionKeys.BagliOgretmenId);
        if (!ogretmenId.HasValue)
        {
            return RedirectToAction(nameof(AccessDenied));
        }

        var ogretmen = await _context.Ogretmenler
            .Include(x => x.Bolum)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == ogretmenId.Value);

        if (ogretmen is null)
        {
            return RedirectToAction(nameof(AccessDenied));
        }

        var acilimIds = await _context.DersAcilimlari
            .Where(x => x.OgretmenId == ogretmenId.Value)
            .Select(x => x.Id)
            .ToListAsync();

        var ogrenciSayilari = await _context.OgrenciDersler
            .Where(x => acilimIds.Contains(x.DersAcilimiId))
            .GroupBy(x => x.DersAcilimiId)
            .Select(x => new { x.Key, Count = x.Select(y => y.OgrenciId).Distinct().Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        var yoklamaSayilari = await _context.Devamsizliklar
            .Where(x => acilimIds.Contains(x.DersAcilimiId))
            .GroupBy(x => x.DersAcilimiId)
            .Select(x => new { x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        var ogrenciListeleri = await _context.OgrenciDersler
            .Where(x => acilimIds.Contains(x.DersAcilimiId))
            .OrderBy(x => x.Ogrenci.Ad)
            .ThenBy(x => x.Ogrenci.Soyad)
            .Select(x => new
            {
                x.DersAcilimiId,
                OgrenciBilgisi = x.Ogrenci.Ad + " " + x.Ogrenci.Soyad + " - " + x.Ogrenci.Numara + " (" +
                                 (x.Ogrenci.Sube != null ? x.Ogrenci.Sube.Bolum.Ad + " " + x.Ogrenci.Sube.SinifSeviyesi + "-" + x.Ogrenci.Sube.SubeKodu : x.Ogrenci.Bolum + " " + x.Ogrenci.Sinif) + ")"
            })
            .ToListAsync();

        var ogrenciMap = ogrenciListeleri
            .GroupBy(x => x.DersAcilimiId)
            .ToDictionary(x => x.Key, x => x.Select(y => y.OgrenciBilgisi).Distinct().ToList());

        var acilimlar = await _context.DersAcilimlari
            .Where(x => x.OgretmenId == ogretmenId.Value)
            .OrderBy(x => x.Ders.DersKodu)
            .Select(x => new
            {
                x.Id,
                x.Ders.DersKodu,
                x.Ders.DersAdi,
                x.AkademikYil,
                x.Donem,
                SubeBilgisi = x.Sube != null ? x.Sube.Bolum.Ad + " / " + x.Sube.SinifSeviyesi + "-" + x.Sube.SubeKodu : "-",
                AtamaTarihi = x.Id
            })
            .ToListAsync();

        var sonNotlar = await _context.Notlar
            .Where(x => acilimIds.Contains(x.DersAcilimiId))
            .OrderByDescending(x => x.GuncellenmeTarihi ?? x.OlusturmaTarihi)
            .Take(5)
            .Select(x => new NotOzetViewModel
            {
                DersKodu = x.DersAcilimi.Ders.DersKodu,
                DersAdi = x.DersAcilimi.Ders.DersAdi,
                Ortalama = x.Ortalama,
                HarfNotu = x.HarfNotu,
                GectiMi = x.GectiMi,
                Tarih = x.GuncellenmeTarihi ?? x.OlusturmaTarihi
            })
            .ToListAsync();

        var model = new OgretmenDashboardViewModel
        {
            KullaniciAdi = HttpContext.Session.GetString(SessionKeys.AdSoyad)
                          ?? HttpContext.Session.GetString(SessionKeys.UserName)
                          ?? string.Empty,
            OgretmenAdiSoyadi = ogretmen.TamAd,
            ProfilFotografUrl = ogretmen.ProfilFotografUrl,
            Bolum = ogretmen.Bolum?.Ad,
            ToplamDers = acilimIds.Count,
            ToplamOgrenci = await _context.OgrenciDersler
                .Where(x => acilimIds.Contains(x.DersAcilimiId))
                .Select(x => x.OgrenciId)
                .Distinct()
                .CountAsync(),
            ToplamNot = await _context.Notlar.CountAsync(x => acilimIds.Contains(x.DersAcilimiId)),
            ToplamYoklama = await _context.Devamsizliklar.CountAsync(x => acilimIds.Contains(x.DersAcilimiId)),
            Dersler = acilimlar.Select(x => new OgretmenDersOzetViewModel
            {
                DersAcilimiId = x.Id,
                DersKodu = x.DersKodu,
                DersAdi = x.DersAdi,
                SubeBilgisi = x.SubeBilgisi + " / " + x.AkademikYil + " " + x.Donem,
                AtamaTarihi = DateTime.Now,
                OgrenciSayisi = ogrenciSayilari.GetValueOrDefault(x.Id),
                YoklamaSayisi = yoklamaSayilari.GetValueOrDefault(x.Id),
                Ogrenciler = ogrenciMap.GetValueOrDefault(x.Id) ?? new List<string>()
            }).ToList(),
            SonNotlar = sonNotlar
        };

        return View(model);
    }

    [Authorize(Roles = UserRoles.Ogrenci)]
    [SessionAuthorize]
    public async Task<IActionResult> StudentDashboard()
    {
        var ogrenciId = HttpContext.Session.GetInt32(SessionKeys.BagliOgrenciId);
        if (!ogrenciId.HasValue)
        {
            return RedirectToAction(nameof(AccessDenied));
        }

        var ogrenci = await _context.Ogrenciler
            .Include(x => x.Sube)
            .ThenInclude(x => x!.Bolum)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == ogrenciId.Value);

        if (ogrenci is null)
        {
            return RedirectToAction(nameof(AccessDenied));
        }

        var notlar = await _context.Notlar
            .Where(x => x.OgrenciId == ogrenciId.Value && x.DersAcilimi.NotlarYayinlandiMi)
            .Include(x => x.DersAcilimi)
            .ThenInclude(x => x.Ders)
            .OrderByDescending(x => x.GuncellenmeTarihi ?? x.OlusturmaTarihi)
            .ToListAsync();

        var yoklamaMap = await _context.Devamsizliklar
            .Where(x => x.OgrenciId == ogrenciId.Value)
            .GroupBy(x => x.DersAcilimiId)
            .Select(x => new
            {
                x.Key,
                Toplam = x.Count(),
                Devamsiz = x.Count(y => !y.KatildiMi)
            })
            .ToDictionaryAsync(x => x.Key, x => new { x.Toplam, x.Devamsiz });

        var dersKayitlari = await _context.OgrenciDersler
            .Where(x => x.OgrenciId == ogrenciId.Value)
            .OrderBy(x => x.DersAcilimi.Ders.DersKodu)
            .Select(x => new
            {
                x.DersAcilimiId,
                x.KayitTarihi,
                x.DersAcilimi.Ders.DersKodu,
                x.DersAcilimi.Ders.DersAdi,
                OgretmenAdiSoyadi = x.DersAcilimi.Ogretmen != null
                    ? ((x.DersAcilimi.Ogretmen.Unvan ?? "") +
                       (string.IsNullOrEmpty(x.DersAcilimi.Ogretmen.Unvan) ? "" : " ") +
                       x.DersAcilimi.Ogretmen.Ad + " " + x.DersAcilimi.Ogretmen.Soyad)
                    : "-",
                SubeBilgisi = x.DersAcilimi.Sube != null ? x.DersAcilimi.Sube.Bolum.Ad + " / " + x.DersAcilimi.Sube.SinifSeviyesi + "-" + x.DersAcilimi.Sube.SubeKodu : "-"
            })
            .ToListAsync();

        var dersler = dersKayitlari.Select(x =>
        {
            var not = notlar.FirstOrDefault(n => n.DersAcilimiId == x.DersAcilimiId);
            return new OgrenciDersOzetViewModel
            {
                DersAcilimiId = x.DersAcilimiId,
                DersKodu = x.DersKodu,
                DersAdi = x.DersAdi,
                OgretmenAdiSoyadi = x.OgretmenAdiSoyadi,
                SubeBilgisi = x.SubeBilgisi,
                KayitTarihi = x.KayitTarihi,
                Ortalama = not?.Ortalama,
                HarfNotu = not?.HarfNotu,
                GectiMi = not?.GectiMi,
                ToplamYoklama = yoklamaMap.GetValueOrDefault(x.DersAcilimiId)?.Toplam ?? 0,
                DevamsizlikSayisi = yoklamaMap.GetValueOrDefault(x.DersAcilimiId)?.Devamsiz ?? 0
            };
        }).ToList();

        var model = new OgrenciDashboardViewModel
        {
            KullaniciAdi = HttpContext.Session.GetString(SessionKeys.AdSoyad)
                          ?? HttpContext.Session.GetString(SessionKeys.UserName)
                          ?? string.Empty,
            OgrenciAdiSoyadi = ogrenci.Ad + " " + ogrenci.Soyad,
            ProfilFotografUrl = ogrenci.ProfilFotografUrl,
            Bolum = ogrenci.Sube?.Bolum.Ad ?? ogrenci.Bolum,
            Sinif = ogrenci.Sube?.SinifSeviyesi ?? ogrenci.Sinif,
            SubeKodu = ogrenci.Sube?.SubeKodu ?? string.Empty,
            ToplamDers = dersler.Count,
            GecenDers = notlar.Count(x => x.GectiMi),
            GenelOrtalama = notlar.Count == 0 ? 0 : Math.Round(notlar.Average(x => x.Ortalama), 2),
            ToplamYoklama = yoklamaMap.Values.Sum(x => x.Toplam),
            DevamsizlikSayisi = yoklamaMap.Values.Sum(x => x.Devamsiz),
            Dersler = dersler,
            SonNotlar = notlar.Take(5).Select(x => new NotOzetViewModel
            {
                DersKodu = x.DersAcilimi.Ders.DersKodu,
                DersAdi = x.DersAcilimi.Ders.DersAdi,
                Ortalama = x.Ortalama,
                HarfNotu = x.HarfNotu,
                GectiMi = x.GectiMi,
                Tarih = x.GuncellenmeTarihi ?? x.OlusturmaTarihi
            }).ToList()
        };

        return View(model);
    }

    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }

    [AllowAnonymous]
    public IActionResult Error()
    {
        return View();
    }
}
