using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Filters;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.Entities;
using OgrenciDersYonetim.Models.ViewModels;

namespace OgrenciDersYonetim.Controllers;

[Authorize(Roles = UserRoles.Admin)]
[SessionAuthorize]
public class BolumController : Controller
{
    private static readonly string[] VarsayilanBolumler =
    {
        "Bilgisayar Muhendisligi Bolumu",
        "Bilisim Sistemleri ve Teknolojileri Bolumu",
        "Elektrik-Elektronik Muhendisligi Bolumu",
        "Endustri Muhendisligi Bolumu",
        "Fizik Bolumu",
        "Gida Muhendisligi Bolumu",
        "Kimya Bolumu",
        "Kimya Muhendisligi Bolumu",
        "Makine Muhendisligi Bolumu",
        "Matematik Bolumu",
        "Metalurji ve Malzeme Muhendisligi Bolumu",
        "Molekuler Biyoloji ve Genetik Bolumu",
        "Yapay Zeka ve Makine Ogrenmesi Bolumu"
    };

    private readonly AppDbContext _context;

    public BolumController(AppDbContext context)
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

        var bolumler = await _context.Bolumler
            .Where(x => x.KullaniciId == userId.Value)
            .OrderBy(x => x.Ad)
            .ToListAsync();

        return View(bolumler);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LoadDefaults()
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var mevcutAdlar = await _context.Bolumler
            .Where(x => x.KullaniciId == userId.Value)
            .Select(x => x.Ad)
            .ToListAsync();

        var eklenecekler = VarsayilanBolumler
            .Where(x => !mevcutAdlar.Contains(x))
            .Select(x => new Bolum
            {
                Ad = x,
                KullaniciId = userId.Value,
                AktifMi = true
            })
            .ToList();

        if (eklenecekler.Count > 0)
        {
            _context.Bolumler.AddRange(eklenecekler);
            await _context.SaveChangesAsync();
        }

        TempData["SuccessMessage"] = eklenecekler.Count == 0
            ? "Varsayilan bolumler zaten yuklu."
            : "Varsayilan bolumler yuklendi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BolumFormViewModel model)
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

        var ad = model.Ad.Trim();

        if (await _context.Bolumler.AnyAsync(x => x.KullaniciId == userId.Value && x.Ad == ad))
        {
            ModelState.AddModelError(nameof(model.Ad), "Bu bolum zaten kayitli.");
            return View(model);
        }

        _context.Bolumler.Add(new Bolum
        {
            Ad = ad,
            KullaniciId = userId.Value,
            AktifMi = true
        });

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Bolum eklendi.";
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

        var bolum = await _context.Bolumler
            .FirstOrDefaultAsync(x => x.Id == id && x.KullaniciId == userId.Value);

        if (bolum is null)
        {
            return NotFound();
        }

        return View(new BolumFormViewModel { Ad = bolum.Ad });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BolumFormViewModel model)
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

        var bolum = await _context.Bolumler
            .FirstOrDefaultAsync(x => x.Id == id && x.KullaniciId == userId.Value);

        if (bolum is null)
        {
            return NotFound();
        }

        var ad = model.Ad.Trim();
        if (await _context.Bolumler.AnyAsync(x => x.KullaniciId == userId.Value && x.Ad == ad && x.Id != id))
        {
            ModelState.AddModelError(nameof(model.Ad), "Bu bolum zaten kayitli.");
            return View(model);
        }

        bolum.Ad = ad;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Bolum guncellendi.";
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

        var bolum = await _context.Bolumler
            .FirstOrDefaultAsync(x => x.Id == id && x.KullaniciId == userId.Value);

        if (bolum is null)
        {
            return NotFound();
        }

        var kullaniliyor = await _context.Subeler.AnyAsync(x => x.BolumId == id)
            || await _context.Ogretmenler.AnyAsync(x => x.BolumId == id);

        if (kullaniliyor)
        {
            TempData["ErrorMessage"] = "Bu bolum kullanildigi icin silinemez.";
            return RedirectToAction(nameof(Index));
        }

        _context.Bolumler.Remove(bolum);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Bolum silindi.";
        return RedirectToAction(nameof(Index));
    }

    private int? GetUserId()
    {
        return HttpContext.Session.GetInt32(SessionKeys.UserId);
    }
}
