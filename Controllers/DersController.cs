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

        var isProjectAdmin = User.IsProjectAdmin();
        var query = _context.Dersler
            .Include(x => x.Kullanici)
            .AsQueryable();
        if (!isProjectAdmin)
        {
            query = query.Where(x => x.KullaniciId == userId.Value);
        }

        var dersler = await query.OrderBy(x => x.DersKodu).ToListAsync();
        ViewBag.IsProjectAdmin = isProjectAdmin;

        return View(dersler);
    }

    public async Task<IActionResult> Details(int id)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();
        var ders = await _context.Dersler
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (ders is null)
        {
            return NotFound();
        }

        return View(ders);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new DersFormViewModel();
        if (User.IsProjectAdmin())
        {
            model.KullaniciListesi = await GetOwnerListAsync();
        }

        return View(model);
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

        var ownerUserId = await ResolveOwnerUserIdAsync(userId.Value, model.HedefKullaniciId);
        if (!ownerUserId.HasValue)
        {
            ModelState.AddModelError(nameof(model.HedefKullaniciId), "Gecerli bir admin seciniz.");
        }

        var ownerUniversiteId = ownerUserId.HasValue
            ? await _context.Kullanicilar
                .Where(x => x.Id == ownerUserId.Value && x.AktifMi && x.Rol == UserRoles.Admin)
                .Select(x => x.UniversiteId)
                .FirstOrDefaultAsync()
            : null;

        if (!ModelState.IsValid)
        {
            if (User.IsProjectAdmin())
            {
                model.KullaniciListesi = await GetOwnerListAsync(model.HedefKullaniciId);
            }
            return View(model);
        }

        var dersKoduVarMi = await _context.Dersler
            .AnyAsync(x => x.KullaniciId == ownerUserId.Value && x.DersKodu == model.DersKodu.Trim());

        if (dersKoduVarMi)
        {
            ModelState.AddModelError(nameof(model.DersKodu), "Bu ders kodu zaten kayitli.");
            if (User.IsProjectAdmin())
            {
                model.KullaniciListesi = await GetOwnerListAsync(model.HedefKullaniciId);
            }
            return View(model);
        }

        var ders = new Ders
        {
            DersKodu = model.DersKodu.Trim(),
            DersAdi = model.DersAdi.Trim(),
            Kredi = model.Kredi,
            EctsKredisi = model.EctsKredisi,
            Aciklama = string.IsNullOrWhiteSpace(model.Aciklama) ? null : model.Aciklama.Trim(),
            UniversiteId = ownerUniversiteId,
            KullaniciId = ownerUserId.Value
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

        var isProjectAdmin = User.IsProjectAdmin();
        var ders = await _context.Dersler
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (ders is null)
        {
            return NotFound();
        }

        var model = new DersFormViewModel
        {
            DersKodu = ders.DersKodu,
            DersAdi = ders.DersAdi,
            Kredi = ders.Kredi,
            EctsKredisi = ders.EctsKredisi,
            Aciklama = ders.Aciklama,
            HedefKullaniciId = ders.KullaniciId
        };

        if (isProjectAdmin)
        {
            model.KullaniciListesi = await GetOwnerListAsync(ders.KullaniciId);
        }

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
            if (User.IsProjectAdmin())
            {
                var mevcutOwnerUserId = await _context.Dersler
                    .Where(x => x.Id == id)
                    .Select(x => (int?)x.KullaniciId)
                    .FirstOrDefaultAsync();
                model.HedefKullaniciId = mevcutOwnerUserId;
                model.KullaniciListesi = await GetOwnerListAsync(mevcutOwnerUserId);
            }
            return View(model);
        }

        var isProjectAdmin = User.IsProjectAdmin();
        var ders = await _context.Dersler
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (ders is null)
        {
            return NotFound();
        }

        var ownerUserId = ders.KullaniciId;
        var dersKoduVarMi = await _context.Dersler
            .AnyAsync(x => x.KullaniciId == ownerUserId && x.DersKodu == model.DersKodu.Trim() && x.Id != id);

        if (dersKoduVarMi)
        {
            ModelState.AddModelError(nameof(model.DersKodu), "Bu ders kodu zaten kayitli.");
            if (User.IsProjectAdmin())
            {
                model.HedefKullaniciId = ownerUserId;
                model.KullaniciListesi = await GetOwnerListAsync(ownerUserId);
            }
            return View(model);
        }

        ders.DersKodu = model.DersKodu.Trim();
        ders.DersAdi = model.DersAdi.Trim();
        ders.Kredi = model.Kredi;
        ders.EctsKredisi = model.EctsKredisi;
        ders.Aciklama = string.IsNullOrWhiteSpace(model.Aciklama) ? null : model.Aciklama.Trim();
        ders.UniversiteId = await _context.Kullanicilar
            .Where(x => x.Id == ders.KullaniciId && x.AktifMi && x.Rol == UserRoles.Admin)
            .Select(x => x.UniversiteId)
            .FirstOrDefaultAsync();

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

        var isProjectAdmin = User.IsProjectAdmin();
        var ders = await _context.Dersler
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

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
}
