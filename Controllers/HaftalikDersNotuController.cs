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

[Authorize]
[SessionAuthorize]
public class HaftalikDersNotuController : Controller
{
    private readonly AppDbContext _context;
    private readonly HaftalikDersNotuDosyaService _dosyaService;

    public HaftalikDersNotuController(AppDbContext context, HaftalikDersNotuDosyaService dosyaService)
    {
        _context = context;
        _dosyaService = dosyaService;
    }

    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.ProjeAdmin + "," + UserRoles.Ogretmen)]
    public async Task<IActionResult> Index(
        int? dersAcilimiId,
        int? haftaNo,
        string? arama,
        DateTime? baslangicTarihi,
        DateTime? bitisTarihi)
    {
        var scope = await GetManageScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var query = _context.HaftalikDersNotlari.AsNoTracking().AsQueryable();

        if (!scope.IsProjectAdmin)
        {
            query = query.Where(x => x.KullaniciId == scope.TenantUserId);
        }

        if (scope.IsTeacher)
        {
            query = query.Where(x => scope.AllowedOpenings.Contains(x.DersAcilimiId));
        }

        if (dersAcilimiId.HasValue && dersAcilimiId.Value > 0)
        {
            query = query.Where(x => x.DersAcilimiId == dersAcilimiId.Value);
        }

        if (haftaNo.HasValue && haftaNo.Value > 0)
        {
            query = query.Where(x => x.HaftaNo == haftaNo.Value);
        }

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var term = arama.Trim();
            query = query.Where(x =>
                x.Konu.Contains(term)
                || (x.Aciklama != null && x.Aciklama.Contains(term))
                || x.DersAcilimi.Ders.DersKodu.Contains(term)
                || x.DersAcilimi.Ders.DersAdi.Contains(term));
        }

        if (baslangicTarihi.HasValue)
        {
            var gun = baslangicTarihi.Value.Date;
            query = query.Where(x =>
                ((x.GuncellenmeTarihi ?? x.OlusturmaTarihi) >= gun));
        }

        if (bitisTarihi.HasValue)
        {
            var ust = bitisTarihi.Value.Date.AddDays(1);
            query = query.Where(x =>
                ((x.GuncellenmeTarihi ?? x.OlusturmaTarihi) < ust));
        }

        var kayitlar = await query
            .OrderByDescending(x => x.GuncellenmeTarihi ?? x.OlusturmaTarihi)
            .ThenBy(x => x.DersAcilimi.Ders.DersKodu)
            .ThenBy(x => x.HaftaNo)
            .Select(x => new HaftalikDersNotuListeItemViewModel
            {
                Id = x.Id,
                DersAcilimiId = x.DersAcilimiId,
                DersKodu = x.DersAcilimi.Ders.DersKodu,
                DersAdi = x.DersAcilimi.Ders.DersAdi,
                SubeBilgisi = x.DersAcilimi.Sube != null
                    ? x.DersAcilimi.Sube.Bolum.Ad + " / " + x.DersAcilimi.Sube.SinifSeviyesi + "-" + x.DersAcilimi.Sube.SubeKodu
                    : "-",
                HaftaNo = x.HaftaNo,
                Konu = x.Konu,
                Aciklama = x.Aciklama,
                DosyaAdi = x.DosyaAdi,
                DosyaYolu = x.DosyaYolu,
                OlusturmaTarihi = x.GuncellenmeTarihi ?? x.OlusturmaTarihi
            })
            .ToListAsync();

        var haftaListesi = new List<SelectListItem>
        {
            new()
            {
                Value = "",
                Text = "Tum haftalar",
                Selected = !haftaNo.HasValue
            }
        };
        for (var i = 1; i <= 20; i++)
        {
            haftaListesi.Add(new SelectListItem
            {
                Value = i.ToString(),
                Text = i + ". Hafta",
                Selected = haftaNo.HasValue && haftaNo.Value == i
            });
        }

        var vm = new HaftalikDersNotuIndexViewModel
        {
            DersAcilimiId = dersAcilimiId,
            HaftaNo = haftaNo,
            Arama = arama,
            BaslangicTarihi = baslangicTarihi,
            BitisTarihi = bitisTarihi,
            DersAcilimiListesi = await GetManageOpeningListAsync(scope, dersAcilimiId),
            HaftaListesi = haftaListesi,
            Kayitlar = kayitlar
        };

        return View(vm);
    }

    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.ProjeAdmin + "," + UserRoles.Ogretmen)]
    [HttpGet]
    public async Task<IActionResult> Create(int? dersAcilimiId)
    {
        var scope = await GetManageScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var model = new HaftalikDersNotuFormViewModel
        {
            DersAcilimiId = dersAcilimiId ?? 0
        };

        model.DersAcilimiListesi = await GetManageOpeningListAsync(scope, dersAcilimiId);
        return View(model);
    }

    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.ProjeAdmin + "," + UserRoles.Ogretmen)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HaftalikDersNotuFormViewModel model)
    {
        var scope = await GetManageScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!ModelState.IsValid)
        {
            model.DersAcilimiListesi = await GetManageOpeningListAsync(scope, model.DersAcilimiId);
            return View(model);
        }

        if (!await HasManageAccessToOpeningAsync(model.DersAcilimiId, scope))
        {
            TempData["ErrorMessage"] = "Gecersiz ders acilimi secimi.";
            ModelState.AddModelError(nameof(model.DersAcilimiId), "Gecersiz ders acilimi secimi.");
            model.DersAcilimiListesi = await GetManageOpeningListAsync(scope, model.DersAcilimiId);
            return View(model);
        }

        var effectiveTenantUserId = await ResolveTenantUserIdAsync(model.DersAcilimiId, scope);
        if (!effectiveTenantUserId.HasValue)
        {
            TempData["ErrorMessage"] = "Gecersiz ders acilimi secimi.";
            ModelState.AddModelError(nameof(model.DersAcilimiId), "Gecersiz ders acilimi secimi.");
            model.DersAcilimiListesi = await GetManageOpeningListAsync(scope, model.DersAcilimiId);
            return View(model);
        }

        var universiteId = await _context.DersAcilimlari
            .Where(x => x.Id == model.DersAcilimiId)
            .Select(x => x.UniversiteId)
            .FirstOrDefaultAsync();

        if (await _context.HaftalikDersNotlari.AnyAsync(x =>
                x.KullaniciId == effectiveTenantUserId.Value &&
                x.DersAcilimiId == model.DersAcilimiId &&
                x.HaftaNo == model.HaftaNo))
        {
            TempData["ErrorMessage"] = "Bu ders acilimi icin ayni haftaya ait not zaten yuklu.";
            ModelState.AddModelError(nameof(model.HaftaNo), "Bu hafta icin not zaten yuklu.");
            model.DersAcilimiListesi = await GetManageOpeningListAsync(scope, model.DersAcilimiId);
            return View(model);
        }

        var uploadResult = await _dosyaService.SaveAsync(model.Dosya);
        if (!uploadResult.Success || string.IsNullOrWhiteSpace(uploadResult.FilePath) || string.IsNullOrWhiteSpace(uploadResult.FileName))
        {
            TempData["ErrorMessage"] = uploadResult.ErrorMessage ?? "Dosya yuklenemedi.";
            ModelState.AddModelError(nameof(model.Dosya), uploadResult.ErrorMessage ?? "Dosya yuklenemedi.");
            model.DersAcilimiListesi = await GetManageOpeningListAsync(scope, model.DersAcilimiId);
            return View(model);
        }

        _context.HaftalikDersNotlari.Add(new HaftalikDersNotu
        {
            KullaniciId = effectiveTenantUserId.Value,
            UniversiteId = universiteId,
            DersAcilimiId = model.DersAcilimiId,
            HaftaNo = model.HaftaNo,
            Konu = model.Konu.Trim(),
            Aciklama = string.IsNullOrWhiteSpace(model.Aciklama) ? null : model.Aciklama.Trim(),
            DosyaAdi = uploadResult.FileName,
            DosyaYolu = uploadResult.FilePath,
            OlusturmaTarihi = DateTime.Now
        });

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Haftalik ders notu yuklendi.";
        return RedirectToAction(nameof(Index), new { dersAcilimiId = model.DersAcilimiId });
    }

    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.ProjeAdmin + "," + UserRoles.Ogretmen)]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var scope = await GetManageScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var query = _context.HaftalikDersNotlari
            .Where(x => x.Id == id);

        if (!scope.IsProjectAdmin)
        {
            query = query.Where(x => x.KullaniciId == scope.TenantUserId);
        }

        if (scope.IsTeacher)
        {
            query = query.Where(x => scope.AllowedOpenings.Contains(x.DersAcilimiId));
        }

        var kayit = await query.FirstOrDefaultAsync();
        if (kayit is null)
        {
            return NotFound();
        }

        var model = new HaftalikDersNotuFormViewModel
        {
            DersAcilimiId = kayit.DersAcilimiId,
            HaftaNo = kayit.HaftaNo,
            Konu = kayit.Konu,
            Aciklama = kayit.Aciklama,
            DosyaAdi = kayit.DosyaAdi,
            DosyaYolu = kayit.DosyaYolu
        };

        model.DersAcilimiListesi = await GetManageOpeningListAsync(scope, kayit.DersAcilimiId);
        return View(model);
    }

    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.ProjeAdmin + "," + UserRoles.Ogretmen)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, HaftalikDersNotuFormViewModel model)
    {
        var scope = await GetManageScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var query = _context.HaftalikDersNotlari
            .Where(x => x.Id == id);

        if (!scope.IsProjectAdmin)
        {
            query = query.Where(x => x.KullaniciId == scope.TenantUserId);
        }

        if (scope.IsTeacher)
        {
            query = query.Where(x => scope.AllowedOpenings.Contains(x.DersAcilimiId));
        }

        var kayit = await query.FirstOrDefaultAsync();
        if (kayit is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            model.DersAcilimiListesi = await GetManageOpeningListAsync(scope, model.DersAcilimiId);
            return View(model);
        }

        if (!await HasManageAccessToOpeningAsync(model.DersAcilimiId, scope))
        {
            TempData["ErrorMessage"] = "Gecersiz ders acilimi secimi.";
            ModelState.AddModelError(nameof(model.DersAcilimiId), "Gecersiz ders acilimi secimi.");
            model.DersAcilimiListesi = await GetManageOpeningListAsync(scope, model.DersAcilimiId);
            return View(model);
        }

        var effectiveTenantUserId = await ResolveTenantUserIdAsync(model.DersAcilimiId, scope);
        if (!effectiveTenantUserId.HasValue)
        {
            TempData["ErrorMessage"] = "Gecersiz ders acilimi secimi.";
            ModelState.AddModelError(nameof(model.DersAcilimiId), "Gecersiz ders acilimi secimi.");
            model.DersAcilimiListesi = await GetManageOpeningListAsync(scope, model.DersAcilimiId);
            return View(model);
        }

        var universiteId = await _context.DersAcilimlari
            .Where(x => x.Id == model.DersAcilimiId)
            .Select(x => x.UniversiteId)
            .FirstOrDefaultAsync();

        if (await _context.HaftalikDersNotlari.AnyAsync(x =>
                x.KullaniciId == effectiveTenantUserId.Value &&
                x.DersAcilimiId == model.DersAcilimiId &&
                x.HaftaNo == model.HaftaNo &&
                x.Id != id))
        {
            TempData["ErrorMessage"] = "Bu ders acilimi icin ayni haftaya ait not zaten yuklu.";
            ModelState.AddModelError(nameof(model.HaftaNo), "Bu hafta icin not zaten yuklu.");
            model.DersAcilimiListesi = await GetManageOpeningListAsync(scope, model.DersAcilimiId);
            return View(model);
        }

        var uploadResult = await _dosyaService.SaveAsync(model.Dosya, kayit.DosyaYolu);
        if (!uploadResult.Success)
        {
            TempData["ErrorMessage"] = uploadResult.ErrorMessage ?? "Dosya yuklenemedi.";
            ModelState.AddModelError(nameof(model.Dosya), uploadResult.ErrorMessage ?? "Dosya yuklenemedi.");
            model.DersAcilimiListesi = await GetManageOpeningListAsync(scope, model.DersAcilimiId);
            return View(model);
        }

        kayit.DersAcilimiId = model.DersAcilimiId;
        kayit.KullaniciId = effectiveTenantUserId.Value;
        kayit.UniversiteId = universiteId;
        kayit.HaftaNo = model.HaftaNo;
        kayit.Konu = model.Konu.Trim();
        kayit.Aciklama = string.IsNullOrWhiteSpace(model.Aciklama) ? null : model.Aciklama.Trim();
        kayit.DosyaYolu = uploadResult.FilePath ?? kayit.DosyaYolu;
        kayit.DosyaAdi = uploadResult.FileName ?? kayit.DosyaAdi;
        kayit.GuncellenmeTarihi = DateTime.Now;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Haftalik ders notu guncellendi.";
        return RedirectToAction(nameof(Index), new { dersAcilimiId = model.DersAcilimiId });
    }

    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.ProjeAdmin + "," + UserRoles.Ogretmen)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var scope = await GetManageScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var query = _context.HaftalikDersNotlari
            .Where(x => x.Id == id);

        if (!scope.IsProjectAdmin)
        {
            query = query.Where(x => x.KullaniciId == scope.TenantUserId);
        }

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
        _dosyaService.DeleteManagedFile(kayit.DosyaYolu);
        _context.HaftalikDersNotlari.Remove(kayit);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Haftalik ders notu silindi.";
        return RedirectToAction(nameof(Index), new { dersAcilimiId });
    }

    [Authorize(Roles = UserRoles.Ogrenci)]
    public async Task<IActionResult> Ogrenci(int? dersAcilimiId)
    {
        var ogrenciId = HttpContext.Session.GetInt32(SessionKeys.BagliOgrenciId);
        if (!ogrenciId.HasValue)
        {
            return RedirectToAction("AccessDenied", "Home");
        }

        var allowedOpenings = await _context.OgrenciDersler
            .Where(x => x.OgrenciId == ogrenciId.Value)
            .Select(x => x.DersAcilimiId)
            .ToListAsync();

        var query = _context.HaftalikDersNotlari
            .Include(x => x.DersAcilimi)
            .ThenInclude(x => x.Ders)
            .Include(x => x.DersAcilimi)
            .ThenInclude(x => x.Sube)
            .ThenInclude(x => x!.Bolum)
            .Where(x => allowedOpenings.Contains(x.DersAcilimiId));

        if (dersAcilimiId.HasValue && dersAcilimiId.Value > 0)
        {
            query = query.Where(x => x.DersAcilimiId == dersAcilimiId.Value);
        }

        var model = await query
            .OrderBy(x => x.DersAcilimi.Ders.DersKodu)
            .ThenBy(x => x.HaftaNo)
            .Select(x => new HaftalikDersNotuListeItemViewModel
            {
                Id = x.Id,
                DersAcilimiId = x.DersAcilimiId,
                DersKodu = x.DersAcilimi.Ders.DersKodu,
                DersAdi = x.DersAcilimi.Ders.DersAdi,
                SubeBilgisi = x.DersAcilimi.Sube != null
                    ? x.DersAcilimi.Sube.Bolum.Ad + " / " + x.DersAcilimi.Sube.SinifSeviyesi + "-" + x.DersAcilimi.Sube.SubeKodu
                    : "-",
                HaftaNo = x.HaftaNo,
                Konu = x.Konu,
                Aciklama = x.Aciklama,
                DosyaAdi = x.DosyaAdi,
                DosyaYolu = x.DosyaYolu,
                OlusturmaTarihi = x.GuncellenmeTarihi ?? x.OlusturmaTarihi
            })
            .ToListAsync();

        ViewBag.DersAcilimiId = dersAcilimiId;
        ViewBag.DersAcilimiListesi = await _context.OgrenciDersler
            .Include(x => x.DersAcilimi)
            .ThenInclude(x => x.Ders)
            .Include(x => x.DersAcilimi)
            .ThenInclude(x => x.Sube)
            .ThenInclude(x => x!.Bolum)
            .Where(x => x.OgrenciId == ogrenciId.Value)
            .OrderBy(x => x.DersAcilimi.Ders.DersKodu)
            .Select(x => new SelectListItem
            {
                Value = x.DersAcilimiId.ToString(),
                Text = x.DersAcilimi.Ders.DersKodu + " - " + x.DersAcilimi.Ders.DersAdi + " / " +
                       (x.DersAcilimi.Sube != null ? x.DersAcilimi.Sube.Bolum.Ad + " " + x.DersAcilimi.Sube.SinifSeviyesi + "-" + x.DersAcilimi.Sube.SubeKodu : "-"),
                Selected = dersAcilimiId.HasValue && dersAcilimiId.Value == x.DersAcilimiId
            })
            .ToListAsync();

        return View(model);
    }

    private async Task<AccessScope?> GetManageScopeAsync()
    {
        var userId = HttpContext.Session.GetInt32(SessionKeys.UserId);
        if (!userId.HasValue)
        {
            return null;
        }

        if (User.IsInRole(UserRoles.Admin) || User.IsInRole(UserRoles.ProjeAdmin))
        {
            return new AccessScope
            {
                TenantUserId = userId.Value,
                IsProjectAdmin = User.IsInRole(UserRoles.ProjeAdmin)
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

    private async Task<bool> HasManageAccessToOpeningAsync(int dersAcilimiId, AccessScope scope)
    {
        if (scope.IsTeacher && !scope.AllowedOpenings.Contains(dersAcilimiId))
        {
            return false;
        }

        return scope.IsProjectAdmin
            ? await _context.DersAcilimlari.AnyAsync(x => x.Id == dersAcilimiId)
            : await _context.DersAcilimlari.AnyAsync(x => x.Id == dersAcilimiId && x.KullaniciId == scope.TenantUserId);
    }

    private async Task<List<SelectListItem>> GetManageOpeningListAsync(AccessScope scope, int? selectedId)
    {
        var query = _context.DersAcilimlari
            .Include(x => x.Ders)
            .Include(x => x.Sube)
            .ThenInclude(x => x!.Bolum)
            .AsQueryable();

        if (!scope.IsProjectAdmin)
        {
            query = query.Where(x => x.KullaniciId == scope.TenantUserId);
        }

        if (scope.IsTeacher)
        {
            query = query.Where(x => scope.AllowedOpenings.Contains(x.Id));
        }

        return await query
            .OrderBy(x => x.Ders.DersKodu)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Ders.DersKodu + " - " + x.Ders.DersAdi + " / " +
                       (x.Sube != null ? x.Sube.Bolum.Ad + " " + x.Sube.SinifSeviyesi + "-" + x.Sube.SubeKodu : "-"),
                Selected = selectedId.HasValue && selectedId.Value == x.Id
            })
            .ToListAsync();
    }

    private async Task<int?> ResolveTenantUserIdAsync(int dersAcilimiId, AccessScope scope)
    {
        if (!scope.IsProjectAdmin)
        {
            return scope.TenantUserId;
        }

        return await _context.DersAcilimlari
            .Where(x => x.Id == dersAcilimiId)
            .Select(x => (int?)x.KullaniciId)
            .FirstOrDefaultAsync();
    }

    private sealed class AccessScope
    {
        public int TenantUserId { get; set; }
        public bool IsProjectAdmin { get; set; }
        public bool IsTeacher { get; set; }
        public List<int> AllowedOpenings { get; set; } = new();
    }
}
