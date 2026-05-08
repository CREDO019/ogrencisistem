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

[Authorize(Roles = UserRoles.Admin + "," + UserRoles.ProjeAdmin)]
[SessionAuthorize]
public class DersAcilimiController : Controller
{
    private readonly AppDbContext _context;
    private readonly HaftalikDersNotuDosyaService _haftalikDersNotuDosyaService;

    public DersAcilimiController(AppDbContext context, HaftalikDersNotuDosyaService haftalikDersNotuDosyaService)
    {
        _context = context;
        _haftalikDersNotuDosyaService = haftalikDersNotuDosyaService;
    }

    public async Task<IActionResult> Index(string? arananDers, int? ogretmenId, int? bolumId)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();

        var query = _context.DersAcilimlari
            .Include(x => x.Ders)
            .Include(x => x.Ogretmen)
            .Include(x => x.Sube)
            .ThenInclude(x => x!.Bolum)
            .AsQueryable();

        if (!isProjectAdmin)
        {
            query = query.Where(x => x.KullaniciId == userId.Value);
        }

        if (!string.IsNullOrWhiteSpace(arananDers))
        {
            var filtre = arananDers.Trim();
            query = query.Where(x =>
                x.Ders.DersKodu.Contains(filtre) ||
                x.Ders.DersAdi.Contains(filtre));
        }

        if (ogretmenId.HasValue && ogretmenId.Value > 0)
        {
            query = query.Where(x => x.OgretmenId == ogretmenId.Value);
        }

        if (bolumId.HasValue && bolumId.Value > 0)
        {
            query = query.Where(x => x.Sube != null && x.Sube.BolumId == bolumId.Value);
        }

        var kayitlar = await query
            .OrderBy(x => x.AkademikYil)
            .ThenBy(x => x.Donem)
            .ThenBy(x => x.Ders.DersKodu)
            .ToListAsync();

        ViewBag.ArananDers = arananDers;
        var ogretmenQuery = _context.Ogretmenler.AsQueryable();
        if (!isProjectAdmin)
        {
            ogretmenQuery = ogretmenQuery.Where(x => x.KullaniciId == userId.Value);
        }

        ViewBag.OgretmenListesi = await ogretmenQuery
            .OrderBy(x => x.Ad)
            .ThenBy(x => x.Soyad)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.TamAd,
                Selected = ogretmenId.HasValue && ogretmenId.Value == x.Id
            })
            .ToListAsync();
        var bolumQuery = _context.Bolumler.AsQueryable();
        if (!isProjectAdmin)
        {
            bolumQuery = bolumQuery.Where(x => x.KullaniciId == userId.Value);
        }

        ViewBag.BolumListesi = await bolumQuery
            .OrderBy(x => x.Ad)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Ad,
                Selected = bolumId.HasValue && bolumId.Value == x.Id
            })
            .ToListAsync();

        return View(kayitlar);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = await FillListsAsync(new DersAcilimiFormViewModel());
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DersAcilimiFormViewModel model)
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

        var createScope = await ResolveCreateScopeAsync(model, userId.Value);
        if (createScope is null)
        {
            ModelState.AddModelError(string.Empty, "Gecerli ders, ogretmen ve sube seciniz.");
            model = await FillListsAsync(model);
            return View(model);
        }

        var yil = model.AkademikYil.Trim();
        var donem = model.Donem.Trim();

        if (await _context.DersAcilimlari.AnyAsync(x =>
                x.KullaniciId == createScope.OwnerUserId &&
                x.DersId == model.DersId &&
                x.SubeId == model.SubeId &&
                x.AkademikYil == yil &&
                x.Donem == donem))
        {
            ModelState.AddModelError(string.Empty, "Bu ders acilimi zaten kayitli.");
            model = await FillListsAsync(model);
            return View(model);
        }

        _context.DersAcilimlari.Add(new DersAcilimi
        {
            KullaniciId = createScope.OwnerUserId,
            UniversiteId = createScope.UniversiteId,
            DersId = model.DersId,
            OgretmenId = model.OgretmenId,
            SubeId = model.SubeId,
            AkademikYil = yil,
            Donem = donem,
            AktifMi = true
        });

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Ders acilimi eklendi.";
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

        var kayit = await _context.DersAcilimlari
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (kayit is null)
        {
            return NotFound();
        }

        var model = new DersAcilimiFormViewModel
        {
            DersId = kayit.DersId,
            OgretmenId = kayit.OgretmenId ?? 0,
            SubeId = kayit.SubeId ?? 0,
            AkademikYil = kayit.AkademikYil,
            Donem = kayit.Donem
        };

        model = await FillListsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DersAcilimiFormViewModel model)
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

        var kayit = await _context.DersAcilimlari
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (kayit is null)
        {
            return NotFound();
        }

        var createScope = await ResolveCreateScopeAsync(model, userId.Value);
        if (createScope is null)
        {
            ModelState.AddModelError(string.Empty, "Gecerli ders, ogretmen ve sube seciniz.");
            model = await FillListsAsync(model);
            return View(model);
        }

        var yil = model.AkademikYil.Trim();
        var donem = model.Donem.Trim();

        if (await _context.DersAcilimlari.AnyAsync(x =>
                x.KullaniciId == createScope.OwnerUserId &&
                x.DersId == model.DersId &&
                x.SubeId == model.SubeId &&
                x.AkademikYil == yil &&
                x.Donem == donem &&
                x.Id != id))
        {
            ModelState.AddModelError(string.Empty, "Bu ders acilimi zaten kayitli.");
            model = await FillListsAsync(model);
            return View(model);
        }

        kayit.DersId = model.DersId;
        kayit.OgretmenId = model.OgretmenId;
        kayit.SubeId = model.SubeId;
        kayit.KullaniciId = createScope.OwnerUserId;
        kayit.UniversiteId = createScope.UniversiteId;
        kayit.AkademikYil = yil;
        kayit.Donem = donem;

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Ders acilimi guncellendi.";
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

        var kayit = await _context.DersAcilimlari
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (kayit is null)
        {
            return NotFound();
        }

        var haftalikNotlar = await _context.HaftalikDersNotlari
            .Where(x => x.DersAcilimiId == kayit.Id)
            .ToListAsync();

        foreach (var haftalikNot in haftalikNotlar)
        {
            _haftalikDersNotuDosyaService.DeleteManagedFile(haftalikNot.DosyaYolu);
        }

        _context.DersAcilimlari.Remove(kayit);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Ders acilimi silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<CreateScope?> ResolveCreateScopeAsync(DersAcilimiFormViewModel model, int userId)
    {
        var isProjectAdmin = User.IsProjectAdmin();

        var ders = await _context.Dersler
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == model.DersId && (isProjectAdmin || x.KullaniciId == userId));
        var ogretmen = await _context.Ogretmenler
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == model.OgretmenId && (isProjectAdmin || x.KullaniciId == userId));
        var sube = await _context.Subeler
            .AsNoTracking()
            .Include(x => x.Bolum)
            .FirstOrDefaultAsync(x => x.Id == model.SubeId && (isProjectAdmin || x.KullaniciId == userId));

        if (ders is null || ogretmen is null || sube is null)
        {
            return null;
        }

        if (ders.KullaniciId != ogretmen.KullaniciId || ders.KullaniciId != sube.KullaniciId)
        {
            return null;
        }

        var universiteId = ders.UniversiteId ?? ogretmen.UniversiteId ?? sube.UniversiteId ?? sube.Bolum?.UniversiteId;
        var universiteUyumsuz = (ders.UniversiteId.HasValue && universiteId.HasValue && ders.UniversiteId != universiteId)
            || (ogretmen.UniversiteId.HasValue && universiteId.HasValue && ogretmen.UniversiteId != universiteId)
            || (sube.UniversiteId.HasValue && universiteId.HasValue && sube.UniversiteId != universiteId);

        if (universiteUyumsuz)
        {
            return null;
        }

        return new CreateScope
        {
            OwnerUserId = ders.KullaniciId,
            UniversiteId = universiteId
        };
    }

    private async Task<DersAcilimiFormViewModel> FillListsAsync(DersAcilimiFormViewModel model)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return model;
        }

        var isProjectAdmin = User.IsProjectAdmin();

        var dersQuery = _context.Dersler.AsQueryable();
        if (!isProjectAdmin)
        {
            dersQuery = dersQuery.Where(x => x.KullaniciId == userId.Value);
        }

        model.DersListesi = await dersQuery
            .OrderBy(x => x.DersKodu)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.DersKodu + " - " + x.DersAdi
            })
            .ToListAsync();

        var ogretmenQuery = _context.Ogretmenler.AsQueryable();
        if (!isProjectAdmin)
        {
            ogretmenQuery = ogretmenQuery.Where(x => x.KullaniciId == userId.Value);
        }

        model.OgretmenListesi = await ogretmenQuery
            .OrderBy(x => x.Ad)
            .ThenBy(x => x.Soyad)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = (string.IsNullOrEmpty(x.Unvan) ? "" : x.Unvan + " ") + x.Ad + " " + x.Soyad + " - " + x.SicilNo
            })
            .ToListAsync();

        var subeQuery = _context.Subeler.AsQueryable();
        if (!isProjectAdmin)
        {
            subeQuery = subeQuery.Where(x => x.KullaniciId == userId.Value);
        }

        model.SubeListesi = await subeQuery
            .OrderBy(x => x.Bolum.Ad)
            .ThenBy(x => x.SinifSeviyesi)
            .ThenBy(x => x.SubeKodu)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Bolum.Ad + " / " + x.SinifSeviyesi + "-" + x.SubeKodu
            })
            .ToListAsync();

        return model;
    }

    private int? GetUserId()
    {
        return HttpContext.Session.GetInt32(SessionKeys.UserId);
    }

    private sealed class CreateScope
    {
        public int OwnerUserId { get; set; }
        public int? UniversiteId { get; set; }
    }
}
