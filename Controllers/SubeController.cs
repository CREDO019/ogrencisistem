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

        var isProjectAdmin = User.IsProjectAdmin();
        var query = _context.Subeler
            .Include(x => x.Bolum)
            .AsQueryable();

        if (!isProjectAdmin)
        {
            query = query.Where(x => x.KullaniciId == userId.Value);
        }

        var subeler = await query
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

        var isProjectAdmin = User.IsProjectAdmin();

        if (!ModelState.IsValid)
        {
            model = await FillListsAsync(model);
            return View(model);
        }

        var bolum = await _context.Bolumler
            .FirstOrDefaultAsync(x => x.Id == model.BolumId && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (bolum is null)
        {
            ModelState.AddModelError(nameof(model.BolumId), "Gecerli bir bolum seciniz.");
            model = await FillListsAsync(model);
            return View(model);
        }

        var ownerUserId = bolum.KullaniciId;
        var subeKodu = model.SubeKodu.Trim().ToUpperInvariant();

        if (await _context.Subeler.AnyAsync(x =>
                x.KullaniciId == ownerUserId &&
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
            KullaniciId = ownerUserId,
            UniversiteId = bolum.UniversiteId,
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

        var isProjectAdmin = User.IsProjectAdmin();
        var sube = await _context.Subeler
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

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

        var isProjectAdmin = User.IsProjectAdmin();
        var sube = await _context.Subeler
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (sube is null)
        {
            return NotFound();
        }

        var ownerUserId = sube.KullaniciId;
        var bolumVarMi = await _context.Bolumler
            .AnyAsync(x => x.Id == model.BolumId && x.KullaniciId == ownerUserId);

        if (!bolumVarMi)
        {
            ModelState.AddModelError(nameof(model.BolumId), "Gecerli bir bolum seciniz.");
            model = await FillListsAsync(model);
            return View(model);
        }

        var subeKodu = model.SubeKodu.Trim().ToUpperInvariant();

        if (await _context.Subeler.AnyAsync(x =>
                x.KullaniciId == ownerUserId &&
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
        sube.UniversiteId = await _context.Bolumler
            .Where(x => x.Id == model.BolumId)
            .Select(x => x.UniversiteId)
            .FirstOrDefaultAsync();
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

        var isProjectAdmin = User.IsProjectAdmin();
        var sube = await _context.Subeler
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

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

        var isProjectAdmin = User.IsProjectAdmin();
        var bolumQuery = _context.Bolumler.AsQueryable();
        if (!isProjectAdmin)
        {
            bolumQuery = bolumQuery.Where(x => x.KullaniciId == userId.Value);
        }

        model.BolumListesi = await bolumQuery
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
