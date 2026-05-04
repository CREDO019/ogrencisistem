using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Filters;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.Entities;
using OgrenciDersYonetim.Models.ViewModels;

namespace OgrenciDersYonetim.Controllers;

[Authorize(Roles = "Admin")]
[SessionAuthorize]
public class DersController : Controller
{
    private readonly AppDbContext _context;

    public DersController(AppDbContext context)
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

        var dersler = await _context.Dersler
            .Where(x => x.KullaniciId == userId.Value)
            .OrderBy(x => x.DersKodu)
            .ToListAsync();

        return View(dersler);
    }

    public async Task<IActionResult> Details(int id)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var ders = await _context.Dersler
            .FirstOrDefaultAsync(x => x.Id == id && x.KullaniciId == userId.Value);

        if (ders is null)
        {
            return NotFound();
        }

        return View(ders);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DersFormViewModel model)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var dersKoduVarMi = await _context.Dersler
            .AnyAsync(x => x.KullaniciId == userId.Value && x.DersKodu == model.DersKodu.Trim());

        if (dersKoduVarMi)
        {
            ModelState.AddModelError(nameof(model.DersKodu), "Bu ders kodu zaten kayitli.");
            return View(model);
        }

        var ders = new Ders
        {
            DersKodu = model.DersKodu.Trim(),
            DersAdi = model.DersAdi.Trim(),
            Kredi = model.Kredi,
            Aciklama = string.IsNullOrWhiteSpace(model.Aciklama) ? null : model.Aciklama.Trim(),
            KullaniciId = userId.Value
        };

        _context.Dersler.Add(ders);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Ders eklendi.";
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

        var ders = await _context.Dersler
            .FirstOrDefaultAsync(x => x.Id == id && x.KullaniciId == userId.Value);

        if (ders is null)
        {
            return NotFound();
        }

        var model = new DersFormViewModel
        {
            DersKodu = ders.DersKodu,
            DersAdi = ders.DersAdi,
            Kredi = ders.Kredi,
            Aciklama = ders.Aciklama
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DersFormViewModel model)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var ders = await _context.Dersler
            .FirstOrDefaultAsync(x => x.Id == id && x.KullaniciId == userId.Value);

        if (ders is null)
        {
            return NotFound();
        }

        var dersKoduVarMi = await _context.Dersler
            .AnyAsync(x => x.KullaniciId == userId.Value && x.DersKodu == model.DersKodu.Trim() && x.Id != id);

        if (dersKoduVarMi)
        {
            ModelState.AddModelError(nameof(model.DersKodu), "Bu ders kodu zaten kayitli.");
            return View(model);
        }

        ders.DersKodu = model.DersKodu.Trim();
        ders.DersAdi = model.DersAdi.Trim();
        ders.Kredi = model.Kredi;
        ders.Aciklama = string.IsNullOrWhiteSpace(model.Aciklama) ? null : model.Aciklama.Trim();

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Ders guncellendi.";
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

        var ders = await _context.Dersler
            .FirstOrDefaultAsync(x => x.Id == id && x.KullaniciId == userId.Value);

        if (ders is null)
        {
            return NotFound();
        }

        _context.Dersler.Remove(ders);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Ders silindi.";
        return RedirectToAction(nameof(Index));
    }

    private int? GetUserId()
    {
        return HttpContext.Session.GetInt32(SessionKeys.UserId);
    }
}
