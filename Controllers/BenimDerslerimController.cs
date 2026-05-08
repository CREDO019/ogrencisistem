using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Filters;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.ViewModels;

namespace OgrenciDersYonetim.Controllers;

[Authorize]
[SessionAuthorize]
public class BenimDerslerimController : Controller
{
    private readonly AppDbContext _context;

    public BenimDerslerimController(AppDbContext context)
    {
        _context = context;
    }

    [Authorize(Roles = UserRoles.Ogretmen)]
    public async Task<IActionResult> Ogretmen()
    {
        var ogretmenId = HttpContext.Session.GetInt32(SessionKeys.BagliOgretmenId);
        if (!ogretmenId.HasValue)
        {
            return RedirectToAction("AccessDenied", "Home");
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

        var atamalar = await _context.DersAcilimlari
            .Where(x => x.OgretmenId == ogretmenId.Value)
            .OrderBy(x => x.Ders.DersKodu)
            .Select(x => new
            {
                x.Id,
                x.Ders.DersKodu,
                x.Ders.DersAdi,
                x.AkademikYil,
                x.Donem,
                SubeBilgisi = x.Sube != null ? x.Sube.Bolum.Ad + " / " + x.Sube.SinifSeviyesi + "-" + x.Sube.SubeKodu : "-"
            })
            .ToListAsync();

        var model = atamalar.Select(x => new OgretmenDersOzetViewModel
        {
            DersAcilimiId = x.Id,
            DersKodu = x.DersKodu,
            DersAdi = x.DersAdi,
            SubeBilgisi = x.SubeBilgisi + " / " + x.AkademikYil + " " + x.Donem,
            AtamaTarihi = DateTime.Now,
            OgrenciSayisi = ogrenciSayilari.GetValueOrDefault(x.Id),
            YoklamaSayisi = yoklamaSayilari.GetValueOrDefault(x.Id),
            Ogrenciler = ogrenciMap.GetValueOrDefault(x.Id) ?? new List<string>()
        }).ToList();

        return View(model);
    }

    [Authorize(Roles = UserRoles.Ogrenci)]
    public async Task<IActionResult> Ogrenci()
    {
        var ogrenciId = HttpContext.Session.GetInt32(SessionKeys.BagliOgrenciId);
        if (!ogrenciId.HasValue)
        {
            return RedirectToAction("AccessDenied", "Home");
        }

        var notlar = await _context.Notlar
            .Where(x => x.OgrenciId == ogrenciId.Value && x.DersAcilimi.NotlarYayinlandiMi)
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

        var dersler = await _context.OgrenciDersler
            .Where(x => x.OgrenciId == ogrenciId.Value)
            .OrderBy(x => x.DersAcilimi.Ders.DersKodu)
            .Select(x => new
            {
                x.KayitTarihi,
                x.DersAcilimiId,
                x.DersAcilimi.Ders.DersKodu,
                x.DersAcilimi.Ders.DersAdi,
                SubeBilgisi = x.DersAcilimi.Sube != null ? x.DersAcilimi.Sube.Bolum.Ad + " / " + x.DersAcilimi.Sube.SinifSeviyesi + "-" + x.DersAcilimi.Sube.SubeKodu : "-",
                OgretmenAdiSoyadi = x.DersAcilimi.Ogretmen != null
                    ? ((x.DersAcilimi.Ogretmen.Unvan ?? "") +
                       (string.IsNullOrEmpty(x.DersAcilimi.Ogretmen.Unvan) ? "" : " ") +
                       x.DersAcilimi.Ogretmen.Ad + " " + x.DersAcilimi.Ogretmen.Soyad)
                    : "-"
            })
            .ToListAsync();

        var model = dersler.Select(x =>
        {
            var not = notlar.FirstOrDefault(n => n.DersAcilimiId == x.DersAcilimiId);
            return new OgrenciDersOzetViewModel
            {
                DersAcilimiId = x.DersAcilimiId,
                DersKodu = x.DersKodu,
                DersAdi = x.DersAdi,
                SubeBilgisi = x.SubeBilgisi,
                OgretmenAdiSoyadi = x.OgretmenAdiSoyadi,
                KayitTarihi = x.KayitTarihi,
                Ortalama = not?.Ortalama,
                HarfNotu = not?.HarfNotu,
                GectiMi = not?.GectiMi,
                ToplamYoklama = yoklamaMap.GetValueOrDefault(x.DersAcilimiId)?.Toplam ?? 0,
                DevamsizlikSayisi = yoklamaMap.GetValueOrDefault(x.DersAcilimiId)?.Devamsiz ?? 0
            };
        }).ToList();

        return View(model);
    }
}
