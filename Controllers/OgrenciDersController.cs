using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Filters;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.Entities;
using OgrenciDersYonetim.Models.ViewModels;

namespace OgrenciDersYonetim.Controllers;

[Authorize(Roles = UserRoles.Admin + "," + UserRoles.ProjeAdmin)]
[SessionAuthorize]
public class OgrenciDersController : Controller
{
    private readonly AppDbContext _context;

    public OgrenciDersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Assign(int? ogrenciId, string? ogrenciArama, int? topluSubeId)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var model = await BuildPageModelAsync(userId.Value, User.IsProjectAdmin(), ogrenciId, ogrenciArama, topluSubeId);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(DersAtamaViewModel model)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();

        if (!ModelState.IsValid)
        {
            model = await BuildPageModelAsync(userId.Value, isProjectAdmin, model.OgrenciId, model.OgrenciArama, model.TopluSubeId);
            return View(model);
        }

        var ogrenci = await _context.Ogrenciler
            .Include(x => x.Sube)
            .ThenInclude(x => x!.Bolum)
            .FirstOrDefaultAsync(x => x.Id == model.OgrenciId && (isProjectAdmin || x.KullaniciId == userId.Value));

        var dersAcilimi = await _context.DersAcilimlari
            .Include(x => x.Sube)
            .ThenInclude(x => x!.Bolum)
            .Include(x => x.Ogretmen)
            .FirstOrDefaultAsync(x => x.Id == model.DersAcilimiId && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (ogrenci is null || dersAcilimi is null || ogrenci.KullaniciId != dersAcilimi.KullaniciId)
        {
            ModelState.AddModelError(string.Empty, "Gecersiz ogrenci veya ders acilimi secimi.");
            model = await BuildPageModelAsync(userId.Value, isProjectAdmin, model.OgrenciId, model.OgrenciArama, model.TopluSubeId);
            return View(model);
        }

        if (ogrenci.SubeId != dersAcilimi.SubeId || dersAcilimi.OgretmenId is null)
        {
            ModelState.AddModelError(string.Empty, "Ogrenci sadece kendi subesine ait ve ogretmeni atanmis derslere eklenebilir.");
            model = await BuildPageModelAsync(userId.Value, isProjectAdmin, model.OgrenciId, model.OgrenciArama, model.TopluSubeId);
            return View(model);
        }

        if (ogrenci.Sube?.BolumId != null && dersAcilimi.Ogretmen?.BolumId != null && ogrenci.Sube.BolumId != dersAcilimi.Ogretmen.BolumId)
        {
            ModelState.AddModelError(string.Empty, "Sadece ogrencinin bolumune ait ogretmenlerin dersleri atanabilir.");
            model = await BuildPageModelAsync(userId.Value, isProjectAdmin, model.OgrenciId, model.OgrenciArama, model.TopluSubeId);
            return View(model);
        }

        var atamaVarMi = await _context.OgrenciDersler
            .AnyAsync(x => x.OgrenciId == model.OgrenciId && x.DersAcilimiId == model.DersAcilimiId);

        if (atamaVarMi)
        {
            ModelState.AddModelError(string.Empty, "Bu ders acilimi zaten bu ogrenciye atanmis.");
            model = await BuildPageModelAsync(userId.Value, isProjectAdmin, model.OgrenciId, model.OgrenciArama, model.TopluSubeId);
            return View(model);
        }

        _context.OgrenciDersler.Add(new OgrenciDers
        {
            OgrenciId = model.OgrenciId,
            DersAcilimiId = model.DersAcilimiId,
            KayitTarihi = DateTime.Now
        });

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Ders atamasi yapildi.";
        return RedirectToAction(nameof(Assign), new { ogrenciId = model.OgrenciId, ogrenciArama = model.OgrenciArama, topluSubeId = model.TopluSubeId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkAssign(int subeId)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();

        var sube = await _context.Subeler
            .Include(x => x.Bolum)
            .FirstOrDefaultAsync(x => x.Id == subeId && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (sube is null)
        {
            TempData["ErrorMessage"] = "Gecerli bir sube seciniz.";
            return RedirectToAction(nameof(Assign));
        }

        var ownerUserId = sube.KullaniciId;
        var ogrenciIds = await _context.Ogrenciler
            .Where(x => x.KullaniciId == ownerUserId && x.SubeId == subeId)
            .Select(x => x.Id)
            .ToListAsync();

        var dersAcilimiIds = await _context.DersAcilimlari
            .Where(x => x.KullaniciId == ownerUserId && x.SubeId == subeId && x.OgretmenId != null)
            .Select(x => x.Id)
            .ToListAsync();

        if (ogrenciIds.Count == 0 || dersAcilimiIds.Count == 0)
        {
            TempData["ErrorMessage"] = "Toplu atama icin bu subede ogrenci veya ogretmenli ders bulunamadi.";
            return RedirectToAction(nameof(Assign), new { topluSubeId = subeId });
        }

        var mevcutAtamalar = await _context.OgrenciDersler
            .Where(x => ogrenciIds.Contains(x.OgrenciId) && dersAcilimiIds.Contains(x.DersAcilimiId))
            .Select(x => new { x.OgrenciId, x.DersAcilimiId })
            .ToListAsync();

        var mevcutSet = mevcutAtamalar
            .Select(x => (x.OgrenciId, x.DersAcilimiId))
            .ToHashSet();

        var yeniKayitlar = new List<OgrenciDers>();

        foreach (var ogrenciId in ogrenciIds)
        {
            foreach (var dersAcilimiId in dersAcilimiIds)
            {
                if (mevcutSet.Contains((ogrenciId, dersAcilimiId)))
                {
                    continue;
                }

                yeniKayitlar.Add(new OgrenciDers
                {
                    OgrenciId = ogrenciId,
                    DersAcilimiId = dersAcilimiId,
                    KayitTarihi = DateTime.Now
                });
            }
        }

        if (yeniKayitlar.Count == 0)
        {
            TempData["SuccessMessage"] = "Bu sube icin atanabilecek yeni ders kalmadi.";
            return RedirectToAction(nameof(Assign), new { topluSubeId = subeId });
        }

        _context.OgrenciDersler.AddRange(yeniKayitlar);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"{sube.Bolum.Ad} / {sube.SinifSeviyesi}-{sube.SubeKodu} subesi icin {yeniKayitlar.Count} yeni ders atamasi yapildi.";
        return RedirectToAction(nameof(Assign), new { topluSubeId = subeId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int ogrenciId, int dersAcilimiId)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();

        var atama = await _context.OgrenciDersler
            .Include(x => x.Ogrenci)
            .Include(x => x.DersAcilimi)
            .FirstOrDefaultAsync(x =>
                x.OgrenciId == ogrenciId &&
                x.DersAcilimiId == dersAcilimiId &&
                (isProjectAdmin || (x.Ogrenci.KullaniciId == userId.Value &&
                                    x.DersAcilimi.KullaniciId == userId.Value)));

        if (atama is null)
        {
            return NotFound();
        }

        _context.OgrenciDersler.Remove(atama);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Ders atamasi silindi.";
        return RedirectToAction(nameof(Assign), new { ogrenciId });
    }

    private async Task<DersAtamaViewModel> BuildPageModelAsync(int userId, bool isProjectAdmin, int? selectedOgrenciId, string? ogrenciArama, int? topluSubeId)
    {
        var model = new DersAtamaViewModel
        {
            OgrenciArama = ogrenciArama?.Trim() ?? string.Empty,
            TopluSubeId = topluSubeId ?? 0
        };

        var subeQuery = _context.Subeler
            .Include(x => x.Bolum)
            .AsQueryable();

        if (!isProjectAdmin)
        {
            subeQuery = subeQuery.Where(x => x.KullaniciId == userId);
        }

        var subeler = await subeQuery
            .OrderBy(x => x.Bolum.Ad)
            .ThenBy(x => x.SinifSeviyesi)
            .ThenBy(x => x.SubeKodu)
            .ToListAsync();

        var ogrenciCountQuery = _context.Ogrenciler.AsQueryable();
        if (!isProjectAdmin)
        {
            ogrenciCountQuery = ogrenciCountQuery.Where(x => x.KullaniciId == userId);
        }

        var ogrenciSayilari = await ogrenciCountQuery
            .Where(x => x.SubeId != null)
            .GroupBy(x => x.SubeId!.Value)
            .Select(x => new { SubeId = x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.SubeId, x => x.Count);

        model.Subeler = subeler
            .Select(x => new SubeSecimItemViewModel
            {
                Id = x.Id,
                Bolum = x.Bolum.Ad,
                Sube = x.SinifSeviyesi + "-" + x.SubeKodu,
                OgrenciSayisi = ogrenciSayilari.GetValueOrDefault(x.Id),
                SeciliMi = model.TopluSubeId == x.Id
            })
            .ToList();

        if (model.TopluSubeId > 0)
        {
            var seciliSube = subeler.FirstOrDefault(x => x.Id == model.TopluSubeId);
            if (seciliSube is not null)
            {
                model.TopluSubeBilgisi = seciliSube.Bolum.Ad + " / " + seciliSube.SinifSeviyesi + "-" + seciliSube.SubeKodu;
                model.TopluSubeOgrenciSayisi = ogrenciSayilari.GetValueOrDefault(seciliSube.Id);

                var topluDersler = await _context.DersAcilimlari
                    .Where(x => x.KullaniciId == seciliSube.KullaniciId && x.SubeId == seciliSube.Id && x.OgretmenId != null)
                    .OrderBy(x => x.Ders.DersKodu)
                    .Include(x => x.Ders)
                    .Include(x => x.Ogretmen)
                    .ToListAsync();

                model.TopluDersAcilimlari = topluDersler
                    .Select(x => new TopluDersAcilimiOzetViewModel
                    {
                        DersKodu = x.Ders.DersKodu,
                        DersAdi = x.Ders.DersAdi,
                        OgretmenAdi = x.Ogretmen != null ? x.Ogretmen.TamAd : "Ogretmen yok",
                        DonemBilgisi = x.AkademikYil + " / " + x.Donem
                    })
                    .ToList();
            }
        }

        var ogrenciQuery = _context.Ogrenciler
            .Include(x => x.Sube)
            .ThenInclude(x => x!.Bolum)
            .AsQueryable();

        if (!isProjectAdmin)
        {
            ogrenciQuery = ogrenciQuery.Where(x => x.KullaniciId == userId);
        }

        if (!string.IsNullOrWhiteSpace(model.OgrenciArama))
        {
            var filtre = model.OgrenciArama;
            ogrenciQuery = ogrenciQuery.Where(x =>
                x.Ad.Contains(filtre) ||
                x.Soyad.Contains(filtre) ||
                (x.Ad + " " + x.Soyad).Contains(filtre) ||
                x.Numara.Contains(filtre));
        }

        var ogrenciler = await ogrenciQuery
            .OrderBy(x => x.Ad)
            .ThenBy(x => x.Soyad)
            .ToListAsync();

        model.Ogrenciler = ogrenciler
            .Select(x => new OgrenciSecimItemViewModel
            {
                Id = x.Id,
                AdSoyad = x.Ad + " " + x.Soyad,
                Numara = x.Numara,
                Bolum = x.Sube?.Bolum.Ad ?? x.Bolum,
                Sube = x.Sube != null ? x.Sube.SinifSeviyesi + "-" + x.Sube.SubeKodu : "-",
                SeciliMi = selectedOgrenciId.HasValue && selectedOgrenciId.Value == x.Id
            })
            .ToList();

        if (!selectedOgrenciId.HasValue)
        {
            return model;
        }

        var seciliOgrenci = ogrenciler.FirstOrDefault(x => x.Id == selectedOgrenciId.Value);
        if (seciliOgrenci is null)
        {
            return model;
        }

        model.OgrenciId = seciliOgrenci.Id;
        model.SeciliOgrenciAdSoyad = seciliOgrenci.Ad + " " + seciliOgrenci.Soyad;
        model.SeciliOgrenciNumara = seciliOgrenci.Numara;
        model.SeciliOgrenciBolum = seciliOgrenci.Sube?.Bolum.Ad ?? seciliOgrenci.Bolum;
        model.SeciliOgrenciSube = seciliOgrenci.Sube != null
            ? seciliOgrenci.Sube.SinifSeviyesi + "-" + seciliOgrenci.Sube.SubeKodu
            : "-";

        var atanmisDersIds = await _context.OgrenciDersler
            .Where(x => x.OgrenciId == seciliOgrenci.Id)
            .Select(x => x.DersAcilimiId)
            .ToListAsync();

        var uygunDersler = await _context.DersAcilimlari
            .Include(x => x.Ders)
            .Include(x => x.Ogretmen)
            .Include(x => x.Sube)
            .ThenInclude(x => x!.Bolum)
            .Where(x =>
                x.KullaniciId == seciliOgrenci.KullaniciId &&
                x.SubeId == seciliOgrenci.SubeId &&
                x.OgretmenId != null &&
                x.Ogretmen != null &&
                (seciliOgrenci.Sube == null || x.Ogretmen.BolumId == seciliOgrenci.Sube.BolumId))
            .OrderBy(x => x.Ders.DersKodu)
            .ThenBy(x => x.Donem)
            .ToListAsync();

        model.UygunDersAcilimlari = uygunDersler
            .Select(x => new DersAcilimiSecimItemViewModel
            {
                DersAcilimiId = x.Id,
                DersKodu = x.Ders.DersKodu,
                DersAdi = x.Ders.DersAdi,
                OgretmenAdi = x.Ogretmen?.TamAd ?? "Ogretmen yok",
                DonemBilgisi = x.AkademikYil + " / " + x.Donem,
                AtanmisMi = atanmisDersIds.Contains(x.Id)
            })
            .ToList();

        model.MevcutAtamalar = await _context.OgrenciDersler
            .Where(x => x.OgrenciId == seciliOgrenci.Id)
            .OrderBy(x => x.DersAcilimi.Ders.DersKodu)
            .Select(x => new OgrenciDersAtamaItemViewModel
            {
                OgrenciId = x.OgrenciId,
                DersAcilimiId = x.DersAcilimiId,
                DersKodu = x.DersAcilimi.Ders.DersKodu,
                DersAdi = x.DersAcilimi.Ders.DersAdi,
                OgretmenAdi = x.DersAcilimi.Ogretmen != null ? x.DersAcilimi.Ogretmen.TamAd : "Ogretmen yok",
                DonemBilgisi = x.DersAcilimi.AkademikYil + " / " + x.DersAcilimi.Donem
            })
            .ToListAsync();

        return model;
    }

    private int? GetUserId()
    {
        return HttpContext.Session.GetInt32(SessionKeys.UserId);
    }
}
