using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Filters;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.Entities;
using OgrenciDersYonetim.Models.ViewModels;

namespace OgrenciDersYonetim.Controllers;

[Authorize(Roles = UserRoles.Admin + "," + UserRoles.ProjeAdmin)]
[SessionAuthorize]
public class OgretmenDersController : Controller
{
    private readonly AppDbContext _context;

    public OgretmenDersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Assign(int? ogretmenId, string? ogretmenArama)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var model = await BuildPageModelAsync(userId.Value, User.IsProjectAdmin(), ogretmenId, ogretmenArama);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(OgretmenDersAtamaViewModel model)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Lutfen formu kontrol ediniz.";
            model = await BuildPageModelAsync(userId.Value, isProjectAdmin, model.OgretmenId, model.OgretmenArama);
            return View(model);
        }

        var ogretmen = await _context.Ogretmenler
            .Include(x => x.Bolum)
            .FirstOrDefaultAsync(x => x.Id == model.OgretmenId && (isProjectAdmin || x.KullaniciId == userId.Value));

        var ders = await _context.Dersler
            .FirstOrDefaultAsync(x => x.Id == model.DersId && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (ogretmen is null || ders is null || ogretmen.KullaniciId != ders.KullaniciId)
        {
            TempData["ErrorMessage"] = "Gecersiz ogretmen veya ders secimi.";
            ModelState.AddModelError(string.Empty, "Gecersiz ogretmen veya ders secimi.");
            model = await BuildPageModelAsync(userId.Value, isProjectAdmin, model.OgretmenId, model.OgretmenArama);
            return View(model);
        }

        var atamaVarMi = await _context.OgretmenDersler
            .AnyAsync(x => x.OgretmenId == model.OgretmenId && x.DersId == model.DersId);

        if (atamaVarMi)
        {
            TempData["ErrorMessage"] = "Bu ders zaten bu ogretmene atanmis.";
            ModelState.AddModelError(string.Empty, "Bu ders zaten bu ogretmene atanmis.");
            model = await BuildPageModelAsync(userId.Value, isProjectAdmin, model.OgretmenId, model.OgretmenArama);
            return View(model);
        }

        var ogretmenDers = new OgretmenDers
        {
            OgretmenId = model.OgretmenId,
            DersId = model.DersId,
            AtamaTarihi = DateTime.Now
        };

        _context.OgretmenDersler.Add(ogretmenDers);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Ders atamasi yapildi.";
        return RedirectToAction(nameof(Assign), new { ogretmenId = model.OgretmenId, ogretmenArama = model.OgretmenArama });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int ogretmenId, int dersId)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();

        var atama = await _context.OgretmenDersler
            .Include(x => x.Ogretmen)
            .Include(x => x.Ders)
            .FirstOrDefaultAsync(x =>
                x.OgretmenId == ogretmenId &&
                x.DersId == dersId &&
                (isProjectAdmin || (x.Ogretmen.KullaniciId == userId.Value &&
                                    x.Ders.KullaniciId == userId.Value)));

        if (atama is null)
        {
            TempData["ErrorMessage"] = "Silinecek atama bulunamadi.";
            return RedirectToAction(nameof(Assign));
        }

        _context.OgretmenDersler.Remove(atama);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Ders atamasi silindi.";
        return RedirectToAction(nameof(Assign), new { ogretmenId });
    }

    private async Task<OgretmenDersAtamaViewModel> BuildPageModelAsync(int userId, bool isProjectAdmin, int? selectedOgretmenId, string? ogretmenArama)
    {
        var model = new OgretmenDersAtamaViewModel
        {
            OgretmenArama = ogretmenArama?.Trim() ?? string.Empty
        };

        var ogretmenQuery = _context.Ogretmenler
            .Include(x => x.Bolum)
            .AsQueryable();

        if (!isProjectAdmin)
        {
            ogretmenQuery = ogretmenQuery.Where(x => x.KullaniciId == userId);
        }

        if (!string.IsNullOrWhiteSpace(model.OgretmenArama))
        {
            var filtre = model.OgretmenArama;
            ogretmenQuery = ogretmenQuery.Where(x =>
                x.Ad.Contains(filtre) ||
                x.Soyad.Contains(filtre) ||
                (x.Ad + " " + x.Soyad).Contains(filtre) ||
                x.SicilNo.Contains(filtre) ||
                (x.Unvan ?? string.Empty).Contains(filtre));
        }

        var ogretmenler = await ogretmenQuery
            .OrderBy(x => x.Ad)
            .ThenBy(x => x.Soyad)
            .ToListAsync();

        model.Ogretmenler = ogretmenler
            .Select(x => new OgretmenSecimItemViewModel
            {
                Id = x.Id,
                AdSoyad = x.TamAd,
                SicilNo = x.SicilNo,
                Bolum = x.Bolum?.Ad ?? "-",
                Brans = x.Brans,
                SeciliMi = selectedOgretmenId.HasValue && selectedOgretmenId.Value == x.Id
            })
            .ToList();

        if (!selectedOgretmenId.HasValue)
        {
            return model;
        }

        var seciliOgretmen = ogretmenler.FirstOrDefault(x => x.Id == selectedOgretmenId.Value);
        if (seciliOgretmen is null)
        {
            return model;
        }

        model.OgretmenId = seciliOgretmen.Id;
        model.SeciliOgretmenAdi = seciliOgretmen.TamAd;
        model.SeciliOgretmenSicilNo = seciliOgretmen.SicilNo;
        model.SeciliOgretmenBolum = seciliOgretmen.Bolum?.Ad ?? "-";
        model.SeciliOgretmenBrans = seciliOgretmen.Brans;

        var atanmisDersIds = await _context.OgretmenDersler
            .Where(x => x.OgretmenId == seciliOgretmen.Id)
            .Select(x => x.DersId)
            .ToListAsync();

        var dersler = await _context.Dersler
            .Where(x => x.KullaniciId == seciliOgretmen.KullaniciId)
            .OrderBy(x => x.DersKodu)
            .ThenBy(x => x.DersAdi)
            .ToListAsync();

        model.Dersler = dersler
            .Select(x => new OgretmenIcinDersSecimItemViewModel
            {
                DersId = x.Id,
                DersKodu = x.DersKodu,
                DersAdi = x.DersAdi,
                Kredi = x.Kredi,
                AtanmisMi = atanmisDersIds.Contains(x.Id)
            })
            .ToList();

        model.MevcutAtamalar = await _context.OgretmenDersler
            .Where(x => x.OgretmenId == seciliOgretmen.Id)
            .OrderBy(x => x.Ders.DersKodu)
            .Select(x => new OgretmenDersAtamaItemViewModel
            {
                OgretmenId = x.OgretmenId,
                DersId = x.DersId,
                DersKodu = x.Ders.DersKodu,
                DersAdi = x.Ders.DersAdi,
                Kredi = x.Ders.Kredi,
                AtamaTarihi = x.AtamaTarihi
            })
            .ToListAsync();

        return model;
    }

    private int? GetUserId()
    {
        return HttpContext.Session.GetInt32(SessionKeys.UserId);
    }
}
