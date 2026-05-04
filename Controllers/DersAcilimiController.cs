using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Filters;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.Entities;
using OgrenciDersYonetim.Models.ViewModels;
using OgrenciDersYonetim.Services;

namespace OgrenciDersYonetim.Controllers;

[Authorize(Roles = UserRoles.Admin)]
[SessionAuthorize]
public class DersAcilimiController : Controller
{
    private readonly AppDbContext _context;
    private readonly HaftalikDersNotuDosyaService _haftalikDersNotuDosyaService;

    public DersAcilimiController(AppDbContext context, HaftalikDersNotuDosyaService haftalikDersNotuDosyaService)
    {
        _context = context;
        _haftalikDersNotuDosyaService = haftalikDersNotuDosyaService;
    }

    public async Task<IActionResult> Index(string? arananDers, int? ogretmenId, int? bolumId)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var query = _context.DersAcilimlari
            .Include(x => x.Ders)
            .Include(x => x.Ogretmen)
            .Include(x => x.Sube)
            .ThenInclude(x => x!.Bolum)
            .Where(x => x.KullaniciId == userId.Value);

        if (!string.IsNullOrWhiteSpace(arananDers))
        {
            var filtre = arananDers.Trim();
            query = query.Where(x =>
                x.Ders.DersKodu.Contains(filtre) ||
                x.Ders.DersAdi.Contains(filtre));
        }

        if (ogretmenId.HasValue && ogretmenId.Value > 0)
        {
            query = query.Where(x => x.OgretmenId == ogretmenId.Value);
        }

        if (bolumId.HasValue && bolumId.Value > 0)
        {
            query = query.Where(x => x.Sube != null && x.Sube.BolumId == bolumId.Value);
        }

        var kayitlar = await query
            .OrderBy(x => x.AkademikYil)
            .ThenBy(x => x.Donem)
            .ThenBy(x => x.Ders.DersKodu)
            .ToListAsync();

        ViewBag.ArananDers = arananDers;
        ViewBag.OgretmenListesi = await _context.Ogretmenler
            .Where(x => x.KullaniciId == userId.Value)
            .OrderBy(x => x.Ad)
            .ThenBy(x => x.Soyad)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.TamAd,
                Selected = ogretmenId.HasValue && ogretmenId.Value == x.Id
            })
            .ToListAsync();
        ViewBag.BolumListesi = await _context.Bolumler
            .Where(x => x.KullaniciId == userId.Value)
            .OrderBy(x => x.Ad)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Ad,
                Selected = bolumId.HasValue && bolumId.Value == x.Id
            })
            .ToListAsync();

        return View(kayitlar);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = await FillListsAsync(new DersAcilimiFormViewModel());
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DersAcilimiFormViewModel model)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            model = await FillListsAsync(model);
            return View(model);
        }

        if (!await IsValidSelectionAsync(model, userId.Value))
        {
            ModelState.AddModelError(string.Empty, "Gecerli ders, ogretmen ve sube seciniz.");
            model = await FillListsAsync(model);
            return View(model);
        }

        var yil = model.AkademikYil.Trim();
        var donem = model.Donem.Trim();

        if (await _context.DersAcilimlari.AnyAsync(x =>
                x.KullaniciId == userId.Value &&
                x.DersId == model.DersId &&
                x.SubeId == model.SubeId &&
                x.AkademikYil == yil &&
                x.Donem == donem))
        {
            ModelState.AddModelError(string.Empty, "Bu ders acilimi zaten kayitli.");
            model = await FillListsAsync(model);
            return View(model);
        }

        _context.DersAcilimlari.Add(new DersAcilimi
        {
            KullaniciId = userId.Value,
            DersId = model.DersId,
            OgretmenId = model.OgretmenId,
            SubeId = model.SubeId,
            AkademikYil = yil,
            Donem = donem,
            AktifMi = true
        });

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Ders acilimi eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var kayit = await _context.DersAcilimlari
            .FirstOrDefaultAsync(x => x.Id == id && x.KullaniciId == userId.Value);

        if (kayit is null)
        {
            return NotFound();
        }

        var model = new DersAcilimiFormViewModel
        {
            DersId = kayit.DersId,
            OgretmenId = kayit.OgretmenId ?? 0,
            SubeId = kayit.SubeId ?? 0,
            AkademikYil = kayit.AkademikYil,
            Donem = kayit.Donem
        };

        model = await FillListsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DersAcilimiFormViewModel model)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            model = await FillListsAsync(model);
            return View(model);
        }

        var kayit = await _context.DersAcilimlari
            .FirstOrDefaultAsync(x => x.Id == id && x.KullaniciId == userId.Value);

        if (kayit is null)
        {
            return NotFound();
        }

        if (!await IsValidSelectionAsync(model, userId.Value))
        {
            ModelState.AddModelError(string.Empty, "Gecerli ders, ogretmen ve sube seciniz.");
            model = await FillListsAsync(model);
            return View(model);
        }

        var yil = model.AkademikYil.Trim();
        var donem = model.Donem.Trim();

        if (await _context.DersAcilimlari.AnyAsync(x =>
                x.KullaniciId == userId.Value &&
                x.DersId == model.DersId &&
                x.SubeId == model.SubeId &&
                x.AkademikYil == yil &&
                x.Donem == donem &&
                x.Id != id))
        {
            ModelState.AddModelError(string.Empty, "Bu ders acilimi zaten kayitli.");
            model = await FillListsAsync(model);
            return View(model);
        }

        kayit.DersId = model.DersId;
        kayit.OgretmenId = model.OgretmenId;
        kayit.SubeId = model.SubeId;
        kayit.AkademikYil = yil;
        kayit.Donem = donem;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Ders acilimi guncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var kayit = await _context.DersAcilimlari
            .FirstOrDefaultAsync(x => x.Id == id && x.KullaniciId == userId.Value);

        if (kayit is null)
        {
            return NotFound();
        }

        var haftalikNotlar = await _context.HaftalikDersNotlari
            .Where(x => x.DersAcilimiId == kayit.Id)
            .ToListAsync();

        foreach (var haftalikNot in haftalikNotlar)
        {
            _haftalikDersNotuDosyaService.DeleteManagedFile(haftalikNot.DosyaYolu);
        }

        _context.DersAcilimlari.Remove(kayit);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Ders acilimi silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> IsValidSelectionAsync(DersAcilimiFormViewModel model, int userId)
    {
        var dersVarMi = await _context.Dersler.AnyAsync(x => x.Id == model.DersId && x.KullaniciId == userId);
        var ogretmenVarMi = await _context.Ogretmenler.AnyAsync(x => x.Id == model.OgretmenId && x.KullaniciId == userId);
        var subeVarMi = await _context.Subeler.AnyAsync(x => x.Id == model.SubeId && x.KullaniciId == userId);
        return dersVarMi && ogretmenVarMi && subeVarMi;
    }

    private async Task<DersAcilimiFormViewModel> FillListsAsync(DersAcilimiFormViewModel model)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return model;
        }

        model.DersListesi = await _context.Dersler
            .Where(x => x.KullaniciId == userId.Value)
            .OrderBy(x => x.DersKodu)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.DersKodu + " - " + x.DersAdi
            })
            .ToListAsync();

        model.OgretmenListesi = await _context.Ogretmenler
            .Where(x => x.KullaniciId == userId.Value)
            .OrderBy(x => x.Ad)
            .ThenBy(x => x.Soyad)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = (string.IsNullOrEmpty(x.Unvan) ? "" : x.Unvan + " ") + x.Ad + " " + x.Soyad + " - " + x.SicilNo
            })
            .ToListAsync();

        model.SubeListesi = await _context.Subeler
            .Where(x => x.KullaniciId == userId.Value)
            .OrderBy(x => x.Bolum.Ad)
            .ThenBy(x => x.SinifSeviyesi)
            .ThenBy(x => x.SubeKodu)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Bolum.Ad + " / " + x.SinifSeviyesi + "-" + x.SubeKodu
            })
            .ToListAsync();

        return model;
    }

    private int? GetUserId()
    {
        return HttpContext.Session.GetInt32(SessionKeys.UserId);
    }
}
