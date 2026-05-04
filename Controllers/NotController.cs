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

[Authorize(Roles = UserRoles.Admin + "," + UserRoles.Ogretmen)]
[SessionAuthorize]
public class NotController : Controller
{
    private readonly AppDbContext _context;
    private readonly NotHesaplamaService _notHesaplamaService;

    public NotController(AppDbContext context, NotHesaplamaService notHesaplamaService)
    {
        _context = context;
        _notHesaplamaService = notHesaplamaService;
    }

    public async Task<IActionResult> Index(int? dersAcilimiId)
    {
        var scope = await GetAccessScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var query = _context.Notlar
            .Include(x => x.Ogrenci)
            .Include(x => x.DersAcilimi)
            .ThenInclude(x => x.Ders)
            .Where(x => x.KullaniciId == scope.TenantUserId);

        if (scope.IsTeacher)
        {
            query = query.Where(x => scope.AllowedOpenings.Contains(x.DersAcilimiId));
        }

        if (dersAcilimiId.HasValue)
        {
            query = query.Where(x => x.DersAcilimiId == dersAcilimiId.Value);
            ViewBag.SelectedDersAcilimiId = dersAcilimiId.Value;
        }

        var notlar = await query
            .OrderBy(x => x.Ogrenci.Ad)
            .ThenBy(x => x.Ogrenci.Soyad)
            .ThenBy(x => x.DersAcilimi.Ders.DersKodu)
            .ToListAsync();

        return View(notlar);
    }

    public async Task<IActionResult> Details(int id)
    {
        var scope = await GetAccessScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var query = _context.Notlar
            .Include(x => x.Ogrenci)
            .Include(x => x.DersAcilimi)
            .ThenInclude(x => x.Ders)
            .Where(x => x.Id == id && x.KullaniciId == scope.TenantUserId);

        if (scope.IsTeacher)
        {
            query = query.Where(x => scope.AllowedOpenings.Contains(x.DersAcilimiId));
        }

        var not = await query.FirstOrDefaultAsync();
        if (not is null)
        {
            return NotFound();
        }

        return View(not);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? dersAcilimiId)
    {
        var scope = await GetAccessScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        // Admin not ekleyemez
        if (!scope.IsTeacher)
        {
            TempData["ErrorMessage"] = "Yetki hatası: Notlar yalnızca öğretmenler tarafından girilebilir.";
            return RedirectToAction(nameof(Index));
        }

        var model = new NotFormViewModel();
        if (dersAcilimiId.HasValue)
        {
            model.DersAcilimiId = dersAcilimiId.Value;
        }

        model = await FillListsAsync(model, scope);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NotFormViewModel model)
    {
        var scope = await GetAccessScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        // Admin not ekleyemez
        if (!scope.IsTeacher)
        {
            TempData["ErrorMessage"] = "Yetki hatası: Notlar yalnızca öğretmenler tarafından girilebilir.";
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Lutfen formu kontrol ediniz.";
            model = await FillListsAsync(model, scope);
            return View(model);
        }

        if (!await IsValidSelectionAsync(model.OgrenciId, model.DersAcilimiId, scope))
        {
            TempData["ErrorMessage"] = "Gecersiz ogrenci veya ders acilimi secimi.";
            ModelState.AddModelError(string.Empty, "Gecersiz ogrenci veya ders acilimi secimi.");
            model = await FillListsAsync(model, scope);
            return View(model);
        }

        if (await _context.Notlar.AnyAsync(x =>
                x.KullaniciId == scope.TenantUserId &&
                x.OgrenciId == model.OgrenciId &&
                x.DersAcilimiId == model.DersAcilimiId))
        {
            TempData["ErrorMessage"] = "Bu ogrenci ve ders acilimi icin not zaten kayitli.";
            ModelState.AddModelError(string.Empty, "Bu ogrenci ve ders acilimi icin not zaten kayitli.");
            model = await FillListsAsync(model, scope);
            return View(model);
        }

        var ortalama = _notHesaplamaService.OrtalamaHesapla(model.Vize, model.Final);

        _context.Notlar.Add(new Not
        {
            OgrenciId = model.OgrenciId,
            DersAcilimiId = model.DersAcilimiId,
            KullaniciId = scope.TenantUserId,
            Vize = model.Vize,
            Final = model.Final,
            Ortalama = ortalama,
            HarfNotu = _notHesaplamaService.HarfNotuHesapla(ortalama),
            GectiMi = _notHesaplamaService.GectiMiHesapla(ortalama),
            Aciklama = string.IsNullOrWhiteSpace(model.Aciklama) ? null : model.Aciklama.Trim(),
            OlusturmaTarihi = DateTime.Now
        });

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Not kaydi eklendi.";
        return RedirectToAction(nameof(Index), new { dersAcilimiId = model.DersAcilimiId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var scope = await GetAccessScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        // Admin not düzenleyemez
        if (!scope.IsTeacher)
        {
            TempData["ErrorMessage"] = "Yetki hatası: Notlar yalnızca öğretmenler tarafından düzenlenebilir.";
            return RedirectToAction(nameof(Index));
        }

        var query = _context.Notlar
            .Where(x => x.Id == id && x.KullaniciId == scope.TenantUserId);

        if (scope.IsTeacher)
        {
            query = query.Where(x => scope.AllowedOpenings.Contains(x.DersAcilimiId));
        }

        var not = await query.FirstOrDefaultAsync();
        if (not is null)
        {
            return NotFound();
        }

        var model = new NotFormViewModel
        {
            OgrenciId = not.OgrenciId,
            DersAcilimiId = not.DersAcilimiId,
            Vize = not.Vize,
            Final = not.Final,
            Aciklama = not.Aciklama
        };

        model = await FillListsAsync(model, scope);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, NotFormViewModel model)
    {
        var scope = await GetAccessScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        // Admin not düzenleyemez
        if (!scope.IsTeacher)
        {
            TempData["ErrorMessage"] = "Yetki hatası: Notlar yalnızca öğretmenler tarafından düzenlenebilir.";
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Lutfen formu kontrol ediniz.";
            model = await FillListsAsync(model, scope);
            return View(model);
        }

        var query = _context.Notlar
            .Where(x => x.Id == id && x.KullaniciId == scope.TenantUserId);

        if (scope.IsTeacher)
        {
            query = query.Where(x => scope.AllowedOpenings.Contains(x.DersAcilimiId));
        }

        var not = await query.FirstOrDefaultAsync();
        if (not is null)
        {
            return NotFound();
        }

        if (!await IsValidSelectionAsync(model.OgrenciId, model.DersAcilimiId, scope))
        {
            TempData["ErrorMessage"] = "Gecersiz ogrenci veya ders acilimi secimi.";
            ModelState.AddModelError(string.Empty, "Gecersiz ogrenci veya ders acilimi secimi.");
            model = await FillListsAsync(model, scope);
            return View(model);
        }

        if (await _context.Notlar.AnyAsync(x =>
                x.KullaniciId == scope.TenantUserId &&
                x.OgrenciId == model.OgrenciId &&
                x.DersAcilimiId == model.DersAcilimiId &&
                x.Id != id))
        {
            TempData["ErrorMessage"] = "Bu ogrenci ve ders acilimi icin not zaten kayitli.";
            ModelState.AddModelError(string.Empty, "Bu ogrenci ve ders acilimi icin not zaten kayitli.");
            model = await FillListsAsync(model, scope);
            return View(model);
        }

        var ortalama = _notHesaplamaService.OrtalamaHesapla(model.Vize, model.Final);

        not.OgrenciId = model.OgrenciId;
        not.DersAcilimiId = model.DersAcilimiId;
        not.Vize = model.Vize;
        not.Final = model.Final;
        not.Ortalama = ortalama;
        not.HarfNotu = _notHesaplamaService.HarfNotuHesapla(ortalama);
        not.GectiMi = _notHesaplamaService.GectiMiHesapla(ortalama);
        not.Aciklama = string.IsNullOrWhiteSpace(model.Aciklama) ? null : model.Aciklama.Trim();
        not.GuncellenmeTarihi = DateTime.Now;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Not kaydi guncellendi.";
        return RedirectToAction(nameof(Index), new { dersAcilimiId = model.DersAcilimiId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var scope = await GetAccessScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        // Admin not silemez
        if (!scope.IsTeacher)
        {
            TempData["ErrorMessage"] = "Yetki hatası: Notlar yalnızca öğretmenler tarafından silinebilir.";
            return RedirectToAction(nameof(Index));
        }

        var query = _context.Notlar
            .Where(x => x.Id == id && x.KullaniciId == scope.TenantUserId);

        if (scope.IsTeacher)
        {
            query = query.Where(x => scope.AllowedOpenings.Contains(x.DersAcilimiId));
        }

        var not = await query.FirstOrDefaultAsync();
        if (not is null)
        {
            return NotFound();
        }

        var dersAcilimiId = not.DersAcilimiId;
        _context.Notlar.Remove(not);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Not kaydi silindi.";
        return RedirectToAction(nameof(Index), new { dersAcilimiId });
    }

    private async Task<AccessScope?> GetAccessScopeAsync()
    {
        var userId = HttpContext.Session.GetInt32(SessionKeys.UserId);
        if (!userId.HasValue)
        {
            return null;
        }

        if (User.IsInRole(UserRoles.Admin))
        {
            return new AccessScope
            {
                TenantUserId = userId.Value
            };
        }

        var ogretmenId = HttpContext.Session.GetInt32(SessionKeys.BagliOgretmenId);
        if (!ogretmenId.HasValue)
        {
            return null;
        }

        var ogretmen = await _context.Ogretmenler
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == ogretmenId.Value);

        if (ogretmen is null)
        {
            return null;
        }

        return new AccessScope
        {
            TenantUserId = ogretmen.KullaniciId,
            IsTeacher = true,
            AllowedOpenings = await _context.DersAcilimlari
                .Where(x => x.OgretmenId == ogretmen.Id)
                .Select(x => x.Id)
                .ToListAsync()
        };
    }

    private async Task<bool> IsValidSelectionAsync(int ogrenciId, int dersAcilimiId, AccessScope scope)
    {
        if (scope.IsTeacher && !scope.AllowedOpenings.Contains(dersAcilimiId))
        {
            return false;
        }

        var acilim = await _context.DersAcilimlari
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == dersAcilimiId && x.KullaniciId == scope.TenantUserId);

        if (acilim is null)
        {
            return false;
        }

        return await _context.OgrenciDersler.AnyAsync(x => x.OgrenciId == ogrenciId && x.DersAcilimiId == dersAcilimiId);
    }

    private async Task<NotFormViewModel> FillListsAsync(NotFormViewModel model, AccessScope scope)
    {
        var acilimQuery = _context.DersAcilimlari
            .Include(x => x.Ders)
            .Include(x => x.Sube)
            .ThenInclude(x => x!.Bolum)
            .Where(x => x.KullaniciId == scope.TenantUserId);

        if (scope.IsTeacher)
        {
            acilimQuery = acilimQuery.Where(x => scope.AllowedOpenings.Contains(x.Id));
        }

        model.DersAcilimiListesi = await acilimQuery
            .OrderBy(x => x.Ders.DersKodu)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Ders.DersKodu + " - " + x.Ders.DersAdi + " / " +
                       (x.Sube != null ? x.Sube.Bolum.Ad + " " + x.Sube.SinifSeviyesi + "-" + x.Sube.SubeKodu : "-")
            })
            .ToListAsync();

        if (scope.IsTeacher)
        {
            var ogrenciler = await _context.OgrenciDersler
                .Include(x => x.Ogrenci)
                .Include(x => x.DersAcilimi)
                .ThenInclude(x => x.Ders)
                .Where(x => scope.AllowedOpenings.Contains(x.DersAcilimiId))
                .OrderBy(x => x.Ogrenci.Ad)
                .ThenBy(x => x.Ogrenci.Soyad)
                .Select(x => new
                {
                    x.OgrenciId,
                    Text = x.Ogrenci.Ad + " " + x.Ogrenci.Soyad + " - " + x.Ogrenci.Numara + " (" + x.DersAcilimi.Ders.DersKodu + ")"
                })
                .ToListAsync();

            model.OgrenciListesi = ogrenciler
                .GroupBy(x => x.OgrenciId)
                .Select(x => new SelectListItem
                {
                    Value = x.Key.ToString(),
                    Text = x.First().Text
                })
                .ToList();

            return model;
        }

        model.OgrenciListesi = await _context.Ogrenciler
            .Where(x => x.KullaniciId == scope.TenantUserId)
            .OrderBy(x => x.Ad)
            .ThenBy(x => x.Soyad)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Ad + " " + x.Soyad + " - " + x.Numara
            })
            .ToListAsync();

        return model;
    }

    private sealed class AccessScope
    {
        public int TenantUserId { get; set; }
        public bool IsTeacher { get; set; }
        public List<int> AllowedOpenings { get; set; } = new();
    }
}
