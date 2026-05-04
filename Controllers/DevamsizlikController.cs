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

[Authorize(Roles = UserRoles.Admin + "," + UserRoles.Ogretmen)]
[SessionAuthorize]
public class DevamsizlikController : Controller
{
    private readonly AppDbContext _context;

    public DevamsizlikController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? dersAcilimiId)
    {
        var scope = await GetAccessScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var query = _context.Devamsizliklar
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

        var kayitlar = await query
            .OrderByDescending(x => x.Tarih)
            .ThenBy(x => x.DersAcilimi.Ders.DersKodu)
            .ThenBy(x => x.Ogrenci.Ad)
            .ToListAsync();

        return View(kayitlar);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? dersAcilimiId, DateTime? tarih)
    {
        var scope = await GetAccessScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var model = new DevamsizlikFormViewModel();
        if (dersAcilimiId.HasValue)
        {
            model.DersAcilimiId = dersAcilimiId.Value;
        }
        if (tarih.HasValue)
        {
            model.Tarih = tarih.Value.Date;
        }

        model = await BuildCreateModelAsync(model, scope);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DevamsizlikFormViewModel model)
    {
        var scope = await GetAccessScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Lutfen formu kontrol ediniz.";
            model = await BuildCreateModelAsync(model, scope);
            return View(model);
        }

        if (scope.IsTeacher && !scope.AllowedOpenings.Contains(model.DersAcilimiId))
        {
            TempData["ErrorMessage"] = "Gecersiz ders acilimi secimi.";
            ModelState.AddModelError(string.Empty, "Gecersiz ders acilimi secimi.");
            model = await BuildCreateModelAsync(model, scope);
            return View(model);
        }

        var tarih = model.Tarih.Date;
        var ogrenciIds = model.Ogrenciler.Select(x => x.OgrenciId).Distinct().ToList();

        var uygunOgrenciler = await _context.OgrenciDersler
            .Where(x => x.DersAcilimiId == model.DersAcilimiId && ogrenciIds.Contains(x.OgrenciId))
            .Select(x => x.OgrenciId)
            .ToListAsync();

        if (uygunOgrenciler.Count != ogrenciIds.Count)
        {
            TempData["ErrorMessage"] = "Derse ait olmayan ogrenciler tespit edildi.";
            ModelState.AddModelError(string.Empty, "Derse ait olmayan ogrenciler tespit edildi.");
            model = await BuildCreateModelAsync(model, scope);
            return View(model);
        }

        var mevcutKayitlar = await _context.Devamsizliklar
            .Where(x =>
                x.KullaniciId == scope.TenantUserId &&
                x.DersAcilimiId == model.DersAcilimiId &&
                ogrenciIds.Contains(x.OgrenciId) &&
                x.Tarih.Date == tarih)
            .ToListAsync();

        var aciklama = string.IsNullOrWhiteSpace(model.Aciklama) ? null : model.Aciklama.Trim();
        var eklenen = 0;
        var guncellenen = 0;

        foreach (var item in model.Ogrenciler)
        {
            var mevcut = mevcutKayitlar.FirstOrDefault(x => x.OgrenciId == item.OgrenciId);
            if (mevcut is null)
            {
                _context.Devamsizliklar.Add(new Devamsizlik
                {
                    OgrenciId = item.OgrenciId,
                    DersAcilimiId = model.DersAcilimiId,
                    KullaniciId = scope.TenantUserId,
                    Tarih = tarih,
                    KatildiMi = item.KatildiMi,
                    Aciklama = aciklama
                });
                eklenen++;
            }
            else
            {
                mevcut.KatildiMi = item.KatildiMi;
                mevcut.Aciklama = aciklama;
                guncellenen++;
            }
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Yoklama kaydedildi. Yeni: {eklenen}, Guncellenen: {guncellenen}";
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

        var query = _context.Devamsizliklar
            .Where(x => x.Id == id && x.KullaniciId == scope.TenantUserId);

        if (scope.IsTeacher)
        {
            query = query.Where(x => scope.AllowedOpenings.Contains(x.DersAcilimiId));
        }

        var kayit = await query.FirstOrDefaultAsync();
        if (kayit is null)
        {
            return NotFound();
        }

        var dersAcilimiId = kayit.DersAcilimiId;
        _context.Devamsizliklar.Remove(kayit);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Yoklama kaydi silindi.";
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

    private async Task<DevamsizlikFormViewModel> BuildCreateModelAsync(DevamsizlikFormViewModel model, AccessScope scope)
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

        if (model.DersAcilimiId <= 0)
        {
            return model;
        }

        var seciliDers = await acilimQuery
            .FirstOrDefaultAsync(x => x.Id == model.DersAcilimiId);

        if (seciliDers is null)
        {
            model.DersAcilimiId = 0;
            return model;
        }

        model.DersBilgisi = seciliDers.Ders.DersKodu + " - " + seciliDers.Ders.DersAdi + " / " +
                            (seciliDers.Sube != null ? seciliDers.Sube.Bolum.Ad + " " + seciliDers.Sube.SinifSeviyesi + "-" + seciliDers.Sube.SubeKodu : "-");

        var mevcutKayitlar = await _context.Devamsizliklar
            .Where(x =>
                x.KullaniciId == scope.TenantUserId &&
                x.DersAcilimiId == model.DersAcilimiId &&
                x.Tarih.Date == model.Tarih.Date)
            .ToListAsync();

        var ogrenciler = await _context.OgrenciDersler
            .Where(x => x.DersAcilimiId == model.DersAcilimiId)
            .Include(x => x.Ogrenci)
            .OrderBy(x => x.Ogrenci.Ad)
            .ThenBy(x => x.Ogrenci.Soyad)
            .Select(x => new DevamsizlikOgrenciItemViewModel
            {
                OgrenciId = x.OgrenciId,
                AdSoyad = x.Ogrenci.Ad + " " + x.Ogrenci.Soyad,
                Numara = x.Ogrenci.Numara,
                KatildiMi = false
            })
            .ToListAsync();

        foreach (var ogrenci in ogrenciler)
        {
            var kayit = mevcutKayitlar.FirstOrDefault(x => x.OgrenciId == ogrenci.OgrenciId);
            if (kayit is not null)
            {
                ogrenci.KatildiMi = kayit.KatildiMi;
                if (string.IsNullOrWhiteSpace(model.Aciklama))
                {
                    model.Aciklama = kayit.Aciklama;
                }
            }
        }

        model.Ogrenciler = ogrenciler;
        return model;
    }

    private sealed class AccessScope
    {
        public int TenantUserId { get; set; }
        public bool IsTeacher { get; set; }
        public List<int> AllowedOpenings { get; set; } = new();
    }
}
