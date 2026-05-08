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

        var isProjectAdmin = User.IsProjectAdmin();

        var query = _context.Bolumler
            .Include(x => x.Kullanici)
            .Include(x => x.Fakulte)
            .Include(x => x.Universite)
            .AsQueryable();
        if (!isProjectAdmin)
        {
            query = query.Where(x => x.KullaniciId == userId.Value);
        }

        var bolumler = await query.OrderBy(x => x.Ad).ToListAsync();
        ViewBag.IsProjectAdmin = isProjectAdmin;
        if (isProjectAdmin)
        {
            ViewBag.KullaniciListesi = await GetOwnerListAsync();
        }
        ViewBag.FakulteListesi = await GetFakulteListAsync(
            isProjectAdmin ? null : userId.Value,
            isProjectAdmin,
            null);

        return View(bolumler);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LoadDefaults(int? hedefKullaniciId, int? hedefFakulteId)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var ownerUserId = await ResolveOwnerUserIdAsync(userId.Value, hedefKullaniciId);
        if (!ownerUserId.HasValue)
        {
            TempData["ErrorMessage"] = "Gecerli bir admin seciniz.";
            return RedirectToAction(nameof(Index));
        }

        var ownerUniversiteId = await GetOwnerUniversiteIdAsync(ownerUserId.Value);
        if (!ownerUniversiteId.HasValue)
        {
            TempData["ErrorMessage"] = "Secilen admin icin universite baglantisi bulunamadi.";
            return RedirectToAction(nameof(Index));
        }

        if (!hedefFakulteId.HasValue || hedefFakulteId.Value <= 0)
        {
            TempData["ErrorMessage"] = "Lutfen varsayilan bolumlerin baglanacagi fakulteyi seciniz.";
            return RedirectToAction(nameof(Index));
        }

        var fakulte = await _context.Fakulteler
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == hedefFakulteId.Value && x.UniversiteId == ownerUniversiteId.Value);

        if (fakulte is null)
        {
            TempData["ErrorMessage"] = "Secilen fakulte, ilgili universiteye ait degil.";
            return RedirectToAction(nameof(Index));
        }

        var mevcutAdlar = await _context.Bolumler
            .Where(x => x.KullaniciId == ownerUserId.Value)
            .Select(x => x.Ad)
            .ToListAsync();

        var eklenecekler = VarsayilanBolumler
            .Where(x => !mevcutAdlar.Contains(x))
            .Select(x => new Bolum
            {
                Ad = x,
                KullaniciId = ownerUserId.Value,
                UniversiteId = ownerUniversiteId.Value,
                FakulteId = fakulte.Id,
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
    public async Task<IActionResult> Create()
    {
        var model = new BolumFormViewModel();
        var currentUserId = GetUserId();
        if (currentUserId.HasValue)
        {
            model.KullaniciListesi = User.IsProjectAdmin() ? await GetOwnerListAsync() : new();
            model.FakulteListesi = await GetFakulteListAsync(
                User.IsProjectAdmin() ? null : currentUserId.Value,
                User.IsProjectAdmin(),
                null);
        }

        return View(model);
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

        var ownerUserId = await ResolveOwnerUserIdAsync(userId.Value, model.HedefKullaniciId);
        if (!ownerUserId.HasValue)
        {
            ModelState.AddModelError(nameof(model.HedefKullaniciId), "Gecerli bir admin seciniz.");
        }

        var ownerUniversiteId = ownerUserId.HasValue
            ? await GetOwnerUniversiteIdAsync(ownerUserId.Value)
            : null;

        var fakulte = ownerUniversiteId.HasValue
            ? await _context.Fakulteler
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == model.FakulteId && x.UniversiteId == ownerUniversiteId.Value)
            : null;

        if (fakulte is null)
        {
            ModelState.AddModelError(nameof(model.FakulteId), "Gecerli bir fakulte seciniz.");
        }

        if (!ModelState.IsValid)
        {
            model.KullaniciListesi = User.IsProjectAdmin() ? await GetOwnerListAsync(model.HedefKullaniciId) : new();
            model.FakulteListesi = await GetFakulteListAsync(ownerUserId, User.IsProjectAdmin(), model.FakulteId);
            return View(model);
        }

        var ad = model.Ad.Trim();

        if (await _context.Bolumler.AnyAsync(x => x.KullaniciId == ownerUserId.Value && x.Ad == ad))
        {
            ModelState.AddModelError(nameof(model.Ad), "Bu bolum zaten kayitli.");
            model.KullaniciListesi = User.IsProjectAdmin() ? await GetOwnerListAsync(model.HedefKullaniciId) : new();
            model.FakulteListesi = await GetFakulteListAsync(ownerUserId, User.IsProjectAdmin(), model.FakulteId);
            return View(model);
        }

        _context.Bolumler.Add(new Bolum
        {
            Ad = ad,
            KullaniciId = ownerUserId.Value,
            UniversiteId = ownerUniversiteId,
            FakulteId = fakulte!.Id,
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

        var isProjectAdmin = User.IsProjectAdmin();
        var bolum = await _context.Bolumler
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (bolum is null)
        {
            return NotFound();
        }

        var model = new BolumFormViewModel
        {
            Ad = bolum.Ad,
            HedefKullaniciId = bolum.KullaniciId,
            FakulteId = bolum.FakulteId ?? 0
        };

        model.KullaniciListesi = isProjectAdmin ? await GetOwnerListAsync(bolum.KullaniciId) : new();
        model.FakulteListesi = await GetFakulteListAsync(bolum.KullaniciId, isProjectAdmin, bolum.FakulteId);

        return View(model);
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
            var mevcutOwnerUserId = await _context.Bolumler
                .Where(x => x.Id == id)
                .Select(x => (int?)x.KullaniciId)
                .FirstOrDefaultAsync();
            model.HedefKullaniciId = mevcutOwnerUserId;
            model.KullaniciListesi = User.IsProjectAdmin() ? await GetOwnerListAsync(mevcutOwnerUserId) : new();
            model.FakulteListesi = await GetFakulteListAsync(mevcutOwnerUserId, User.IsProjectAdmin(), model.FakulteId);
            return View(model);
        }

        var isProjectAdmin = User.IsProjectAdmin();
        var bolum = await _context.Bolumler
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (bolum is null)
        {
            return NotFound();
        }

        var ad = model.Ad.Trim();
        var ownerUserId = bolum.KullaniciId;
        var ownerUniversiteId = await GetOwnerUniversiteIdAsync(ownerUserId);
        var fakulte = ownerUniversiteId.HasValue
            ? await _context.Fakulteler
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == model.FakulteId && x.UniversiteId == ownerUniversiteId.Value)
            : null;

        if (fakulte is null)
        {
            ModelState.AddModelError(nameof(model.FakulteId), "Gecerli bir fakulte seciniz.");
            model.HedefKullaniciId = ownerUserId;
            model.KullaniciListesi = User.IsProjectAdmin() ? await GetOwnerListAsync(ownerUserId) : new();
            model.FakulteListesi = await GetFakulteListAsync(ownerUserId, User.IsProjectAdmin(), model.FakulteId);
            return View(model);
        }

        if (await _context.Bolumler.AnyAsync(x => x.KullaniciId == ownerUserId && x.Ad == ad && x.Id != id))
        {
            ModelState.AddModelError(nameof(model.Ad), "Bu bolum zaten kayitli.");
            model.HedefKullaniciId = ownerUserId;
            model.KullaniciListesi = User.IsProjectAdmin() ? await GetOwnerListAsync(ownerUserId) : new();
            model.FakulteListesi = await GetFakulteListAsync(ownerUserId, User.IsProjectAdmin(), model.FakulteId);
            return View(model);
        }

        bolum.Ad = ad;
        bolum.FakulteId = fakulte.Id;
        bolum.UniversiteId = fakulte.UniversiteId;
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

        var isProjectAdmin = User.IsProjectAdmin();
        var bolum = await _context.Bolumler
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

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

    private async Task<int?> ResolveOwnerUserIdAsync(int currentUserId, int? selectedUserId)
    {
        if (!User.IsProjectAdmin())
        {
            return currentUserId;
        }

        if (!selectedUserId.HasValue || selectedUserId.Value <= 0)
        {
            return null;
        }

        return await _context.Kullanicilar
            .AnyAsync(x => x.Id == selectedUserId.Value && x.AktifMi && x.Rol == UserRoles.Admin)
            ? selectedUserId.Value
            : null;
    }

    private async Task<List<SelectListItem>> GetOwnerListAsync(int? selectedId = null)
    {
        return await _context.Kullanicilar
            .AsNoTracking()
            .Where(x => x.AktifMi && x.Rol == UserRoles.Admin)
            .OrderBy(x => x.AdSoyad)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.AdSoyad + " (" + x.UserName + ")",
                Selected = selectedId.HasValue && x.Id == selectedId.Value
            })
            .ToListAsync();
    }

    private async Task<int?> GetOwnerUniversiteIdAsync(int ownerUserId)
    {
        return await _context.Kullanicilar
            .Where(x => x.Id == ownerUserId && x.AktifMi && x.Rol == UserRoles.Admin)
            .Select(x => x.UniversiteId)
            .FirstOrDefaultAsync();
    }

    private async Task<List<SelectListItem>> GetFakulteListAsync(int? ownerUserId, bool isProjectAdmin, int? selectedId)
    {
        var query = _context.Fakulteler
            .AsNoTracking()
            .Include(x => x.Universite)
            .AsQueryable();

        if (isProjectAdmin)
        {
            if (ownerUserId.HasValue)
            {
                var universiteId = await GetOwnerUniversiteIdAsync(ownerUserId.Value);
                if (universiteId.HasValue)
                {
                    query = query.Where(x => x.UniversiteId == universiteId.Value);
                }
            }
        }
        else if (ownerUserId.HasValue)
        {
            var universiteId = await GetOwnerUniversiteIdAsync(ownerUserId.Value);
            query = universiteId.HasValue
                ? query.Where(x => x.UniversiteId == universiteId.Value)
                : query.Where(x => false);
        }

        return await query
            .OrderBy(x => x.Universite.Ad)
            .ThenBy(x => x.Ad)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = isProjectAdmin
                    ? x.Universite.Ad + " / " + x.Ad
                    : x.Ad,
                Selected = selectedId.HasValue && x.Id == selectedId.Value
            })
            .ToListAsync();
    }
}
