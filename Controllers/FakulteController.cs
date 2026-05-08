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
public class FakulteController : Controller
{
    private readonly AppDbContext _context;

    public FakulteController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? universiteId)
    {
        var currentUserId = HttpContext.Session.GetInt32(SessionKeys.UserId);
        if (!currentUserId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();
        var targetUniversiteId = universiteId;

        if (!isProjectAdmin)
        {
            targetUniversiteId = await _context.Kullanicilar
                .Where(x => x.Id == currentUserId.Value)
                .Select(x => x.UniversiteId)
                .FirstOrDefaultAsync();
        }

        var universiteListesi = await GetUniversiteListAsync(targetUniversiteId, isProjectAdmin, currentUserId.Value);

        var query = _context.Fakulteler
            .Include(x => x.Universite)
            .AsQueryable();

        if (targetUniversiteId.HasValue)
        {
            query = query.Where(x => x.UniversiteId == targetUniversiteId.Value);
        }
        else if (!isProjectAdmin)
        {
            query = query.Where(x => false);
        }

        var fakulteList = await query
            .OrderBy(x => x.Universite.Ad)
            .ThenBy(x => x.Ad)
            .Select(x => new FakulteListItemViewModel
            {
                Id = x.Id,
                UniversiteAdi = x.Universite.Ad,
                Ad = x.Ad,
                Telefon = x.Telefon,
                WebAdresi = x.WebAdresi,
                AktifMi = x.AktifMi,
                BolumSayisi = x.Bolumler.Count
            })
            .ToListAsync();

        return View(new FakulteIndexViewModel
        {
            UniversiteId = targetUniversiteId,
            UniversiteListesi = universiteListesi,
            Fakulteler = fakulteList
        });
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? universiteId)
    {
        var currentUserId = HttpContext.Session.GetInt32(SessionKeys.UserId);
        if (!currentUserId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();
        var targetUniversiteId = universiteId;

        if (!isProjectAdmin)
        {
            targetUniversiteId = await _context.Kullanicilar
                .Where(x => x.Id == currentUserId.Value)
                .Select(x => x.UniversiteId)
                .FirstOrDefaultAsync();
        }

        var model = new FakulteFormViewModel
        {
            UniversiteId = targetUniversiteId ?? 0,
            UniversiteListesi = await GetUniversiteListAsync(targetUniversiteId, isProjectAdmin, currentUserId.Value)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FakulteFormViewModel model)
    {
        var currentUserId = HttpContext.Session.GetInt32(SessionKeys.UserId);
        if (!currentUserId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();
        var resolvedUniversiteId = await ResolveUniversiteIdAsync(model.UniversiteId, isProjectAdmin, currentUserId.Value);

        if (!resolvedUniversiteId.HasValue)
        {
            ModelState.AddModelError(nameof(model.UniversiteId), "Gecerli bir universite seciniz.");
        }

        if (!ModelState.IsValid)
        {
            model.UniversiteListesi = await GetUniversiteListAsync(model.UniversiteId, isProjectAdmin, currentUserId.Value);
            return View(model);
        }

        var ad = model.Ad.Trim();
        if (await _context.Fakulteler.AnyAsync(x => x.UniversiteId == resolvedUniversiteId.Value && x.Ad == ad))
        {
            ModelState.AddModelError(nameof(model.Ad), "Bu fakultenin adi zaten kayitli.");
            model.UniversiteListesi = await GetUniversiteListAsync(model.UniversiteId, isProjectAdmin, currentUserId.Value);
            return View(model);
        }

        _context.Fakulteler.Add(new Fakulte
        {
            UniversiteId = resolvedUniversiteId.Value,
            Ad = ad,
            Telefon = Normalize(model.Telefon),
            WebAdresi = Normalize(model.WebAdresi),
            AdresIl = Normalize(model.AdresIl),
            AdresIlce = Normalize(model.AdresIlce),
            AcikAdres = Normalize(model.AcikAdres),
            AktifMi = model.AktifMi
        });

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Fakulte eklendi.";
        return RedirectToAction(nameof(Index), new { universiteId = resolvedUniversiteId.Value });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var currentUserId = HttpContext.Session.GetInt32(SessionKeys.UserId);
        if (!currentUserId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();
        var fakulte = await GetAuthorizedQuery(isProjectAdmin, currentUserId.Value)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (fakulte is null)
        {
            return NotFound();
        }

        var model = new FakulteFormViewModel
        {
            Id = fakulte.Id,
            UniversiteId = fakulte.UniversiteId,
            Ad = fakulte.Ad,
            Telefon = fakulte.Telefon,
            WebAdresi = fakulte.WebAdresi,
            AdresIl = fakulte.AdresIl,
            AdresIlce = fakulte.AdresIlce,
            AcikAdres = fakulte.AcikAdres,
            AktifMi = fakulte.AktifMi,
            UniversiteListesi = await GetUniversiteListAsync(fakulte.UniversiteId, isProjectAdmin, currentUserId.Value)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, FakulteFormViewModel model)
    {
        var currentUserId = HttpContext.Session.GetInt32(SessionKeys.UserId);
        if (!currentUserId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();
        var fakulte = await GetAuthorizedQuery(isProjectAdmin, currentUserId.Value)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (fakulte is null)
        {
            return NotFound();
        }

        var resolvedUniversiteId = await ResolveUniversiteIdAsync(model.UniversiteId, isProjectAdmin, currentUserId.Value);
        if (!resolvedUniversiteId.HasValue)
        {
            ModelState.AddModelError(nameof(model.UniversiteId), "Gecerli bir universite seciniz.");
        }

        if (!ModelState.IsValid)
        {
            model.UniversiteListesi = await GetUniversiteListAsync(model.UniversiteId, isProjectAdmin, currentUserId.Value);
            return View(model);
        }

        var ad = model.Ad.Trim();
        if (await _context.Fakulteler.AnyAsync(x => x.UniversiteId == resolvedUniversiteId.Value && x.Ad == ad && x.Id != id))
        {
            ModelState.AddModelError(nameof(model.Ad), "Bu fakultenin adi zaten kayitli.");
            model.UniversiteListesi = await GetUniversiteListAsync(model.UniversiteId, isProjectAdmin, currentUserId.Value);
            return View(model);
        }

        fakulte.UniversiteId = resolvedUniversiteId.Value;
        fakulte.Ad = ad;
        fakulte.Telefon = Normalize(model.Telefon);
        fakulte.WebAdresi = Normalize(model.WebAdresi);
        fakulte.AdresIl = Normalize(model.AdresIl);
        fakulte.AdresIlce = Normalize(model.AdresIlce);
        fakulte.AcikAdres = Normalize(model.AcikAdres);
        fakulte.AktifMi = model.AktifMi;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Fakulte guncellendi.";
        return RedirectToAction(nameof(Index), new { universiteId = resolvedUniversiteId.Value });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var currentUserId = HttpContext.Session.GetInt32(SessionKeys.UserId);
        if (!currentUserId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();
        var fakulte = await GetAuthorizedQuery(isProjectAdmin, currentUserId.Value)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (fakulte is null)
        {
            return NotFound();
        }

        if (await _context.Bolumler.AnyAsync(x => x.FakulteId == id))
        {
            TempData["ErrorMessage"] = "Bu fakulteye bagli bolumler oldugu icin silinemez.";
            return RedirectToAction(nameof(Index), new { universiteId = fakulte.UniversiteId });
        }

        var universiteId = fakulte.UniversiteId;
        _context.Fakulteler.Remove(fakulte);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Fakulte silindi.";
        return RedirectToAction(nameof(Index), new { universiteId });
    }

    private IQueryable<Fakulte> GetAuthorizedQuery(bool isProjectAdmin, int currentUserId)
    {
        var query = _context.Fakulteler.AsQueryable();
        if (isProjectAdmin)
        {
            return query;
        }

        return query.Where(x => x.Universite.Kullanicilar.Any(k => k.Id == currentUserId));
    }

    private async Task<int?> ResolveUniversiteIdAsync(int universiteId, bool isProjectAdmin, int currentUserId)
    {
        if (isProjectAdmin)
        {
            return await _context.Universiteler.AnyAsync(x => x.Id == universiteId)
                ? universiteId
                : null;
        }

        var currentUniversiteId = await _context.Kullanicilar
            .Where(x => x.Id == currentUserId)
            .Select(x => x.UniversiteId)
            .FirstOrDefaultAsync();

        return currentUniversiteId == universiteId ? universiteId : null;
    }

    private async Task<List<SelectListItem>> GetUniversiteListAsync(int? selectedId, bool isProjectAdmin, int currentUserId)
    {
        var query = _context.Universiteler.AsNoTracking().AsQueryable();
        if (!isProjectAdmin)
        {
            var currentUniversiteId = await _context.Kullanicilar
                .Where(x => x.Id == currentUserId)
                .Select(x => x.UniversiteId)
                .FirstOrDefaultAsync();

            query = query.Where(x => x.Id == currentUniversiteId);
        }

        return await query
            .OrderBy(x => x.Ad)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Ad,
                Selected = selectedId.HasValue && x.Id == selectedId.Value
            })
            .ToListAsync();
    }

    private static string? Normalize(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
