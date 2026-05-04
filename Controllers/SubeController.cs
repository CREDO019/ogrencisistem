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

[Authorize(Roles = UserRoles.Admin)]
[SessionAuthorize]
public class SubeController : Controller
{
    private readonly AppDbContext _context;

    public SubeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var subeler = await _context.Subeler
            .Include(x => x.Bolum)
            .Where(x => x.KullaniciId == userId.Value)
            .OrderBy(x => x.Bolum.Ad)
            .ThenBy(x => x.SinifSeviyesi)
            .ThenBy(x => x.SubeKodu)
            .ToListAsync();

        return View(subeler);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = await FillListsAsync(new SubeFormViewModel());
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SubeFormViewModel model)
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

        var bolumVarMi = await _context.Bolumler
            .AnyAsync(x => x.Id == model.BolumId && x.KullaniciId == userId.Value);

        if (!bolumVarMi)
        {
            ModelState.AddModelError(nameof(model.BolumId), "Gecerli bir bolum seciniz.");
            model = await FillListsAsync(model);
            return View(model);
        }

        var subeKodu = model.SubeKodu.Trim().ToUpperInvariant();

        if (await _context.Subeler.AnyAsync(x =>
                x.KullaniciId == userId.Value &&
                x.BolumId == model.BolumId &&
                x.SinifSeviyesi == model.SinifSeviyesi &&
                x.SubeKodu == subeKodu))
        {
            ModelState.AddModelError(string.Empty, "Bu sube zaten kayitli.");
            model = await FillListsAsync(model);
            return View(model);
        }

        _context.Subeler.Add(new Sube
        {
            KullaniciId = userId.Value,
            BolumId = model.BolumId,
            SinifSeviyesi = model.SinifSeviyesi,
            SubeKodu = subeKodu,
            AktifMi = true
        });

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Sube eklendi.";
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

        var sube = await _context.Subeler
            .FirstOrDefaultAsync(x => x.Id == id && x.KullaniciId == userId.Value);

        if (sube is null)
        {
            return NotFound();
        }

        var model = new SubeFormViewModel
        {
            BolumId = sube.BolumId,
            SinifSeviyesi = sube.SinifSeviyesi,
            SubeKodu = sube.SubeKodu
        };

        model = await FillListsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SubeFormViewModel model)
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

        var sube = await _context.Subeler
            .FirstOrDefaultAsync(x => x.Id == id && x.KullaniciId == userId.Value);

        if (sube is null)
        {
            return NotFound();
        }

        var bolumVarMi = await _context.Bolumler
            .AnyAsync(x => x.Id == model.BolumId && x.KullaniciId == userId.Value);

        if (!bolumVarMi)
        {
            ModelState.AddModelError(nameof(model.BolumId), "Gecerli bir bolum seciniz.");
            model = await FillListsAsync(model);
            return View(model);
        }

        var subeKodu = model.SubeKodu.Trim().ToUpperInvariant();

        if (await _context.Subeler.AnyAsync(x =>
                x.KullaniciId == userId.Value &&
                x.BolumId == model.BolumId &&
                x.SinifSeviyesi == model.SinifSeviyesi &&
                x.SubeKodu == subeKodu &&
                x.Id != id))
        {
            ModelState.AddModelError(string.Empty, "Bu sube zaten kayitli.");
            model = await FillListsAsync(model);
            return View(model);
        }

        sube.BolumId = model.BolumId;
        sube.SinifSeviyesi = model.SinifSeviyesi;
        sube.SubeKodu = subeKodu;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Sube guncellendi.";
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

        var sube = await _context.Subeler
            .FirstOrDefaultAsync(x => x.Id == id && x.KullaniciId == userId.Value);

        if (sube is null)
        {
            return NotFound();
        }

        var kullaniliyor = await _context.Ogrenciler.AnyAsync(x => x.SubeId == id)
            || await _context.DersAcilimlari.AnyAsync(x => x.SubeId == id);

        if (kullaniliyor)
        {
            TempData["ErrorMessage"] = "Bu sube kullanildigi icin silinemez.";
            return RedirectToAction(nameof(Index));
        }

        _context.Subeler.Remove(sube);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Sube silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<SubeFormViewModel> FillListsAsync(SubeFormViewModel model)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return model;
        }

        model.BolumListesi = await _context.Bolumler
            .Where(x => x.KullaniciId == userId.Value)
            .OrderBy(x => x.Ad)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Ad
            })
            .ToListAsync();

        return model;
    }

    private int? GetUserId()
    {
        return HttpContext.Session.GetInt32(SessionKeys.UserId);
    }
}
