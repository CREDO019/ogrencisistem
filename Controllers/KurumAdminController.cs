using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Filters;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.Entities;
using OgrenciDersYonetim.Models.ViewModels;
using OgrenciDersYonetim.Services;

namespace OgrenciDersYonetim.Controllers;

[Authorize(Roles = UserRoles.ProjeAdmin)]
[SessionAuthorize]
public class KurumAdminController : Controller
{
    private readonly AppDbContext _context;
    private readonly PasswordHasherService _passwordHasherService;

    public KurumAdminController(AppDbContext context, PasswordHasherService passwordHasherService)
    {
        _context = context;
        _passwordHasherService = passwordHasherService;
    }

    public async Task<IActionResult> Index(string? arama, string? durum)
    {
        var query = _context.Kullanicilar
            .AsNoTracking()
            .Where(x => x.Rol == UserRoles.Admin);

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var term = arama.Trim();
            query = query.Where(x =>
                x.AdSoyad.Contains(term) ||
                x.UserName.Contains(term) ||
                x.Email.Contains(term));
        }

        if (string.Equals(durum, "aktif", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(x => x.AktifMi);
        }
        else if (string.Equals(durum, "pasif", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(x => !x.AktifMi);
        }

        var adminler = await query
            .OrderBy(x => x.AdSoyad)
            .Select(x => new
            {
                x.Id,
                x.AdSoyad,
                x.UserName,
                x.Email,
                x.AktifMi,
                UniversiteAdi = x.Universite != null ? x.Universite.Ad : null
            })
            .ToListAsync();

        var adminIds = adminler.Select(x => x.Id).ToList();

        var bolumSayilari = await _context.Bolumler
            .Where(x => adminIds.Contains(x.KullaniciId))
            .GroupBy(x => x.KullaniciId)
            .Select(x => new { x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        var subeSayilari = await _context.Subeler
            .Where(x => adminIds.Contains(x.KullaniciId))
            .GroupBy(x => x.KullaniciId)
            .Select(x => new { x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        var ogrenciSayilari = await _context.Ogrenciler
            .Where(x => adminIds.Contains(x.KullaniciId))
            .GroupBy(x => x.KullaniciId)
            .Select(x => new { x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        var ogretmenSayilari = await _context.Ogretmenler
            .Where(x => adminIds.Contains(x.KullaniciId))
            .GroupBy(x => x.KullaniciId)
            .Select(x => new { x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        var dersSayilari = await _context.Dersler
            .Where(x => adminIds.Contains(x.KullaniciId))
            .GroupBy(x => x.KullaniciId)
            .Select(x => new { x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        var acilimSayilari = await _context.DersAcilimlari
            .Where(x => adminIds.Contains(x.KullaniciId))
            .GroupBy(x => x.KullaniciId)
            .Select(x => new { x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        var model = new KurumAdminIndexViewModel
        {
            Arama = arama,
            Durum = durum,
            ToplamAdmin = adminler.Count,
            AktifAdmin = adminler.Count(x => x.AktifMi),
            PasifAdmin = adminler.Count(x => !x.AktifMi),
            Adminler = adminler.Select(x => new KurumAdminListItemViewModel
            {
                Id = x.Id,
                AdSoyad = x.AdSoyad,
                UserName = x.UserName,
                Email = x.Email,
                UniversiteAdi = x.UniversiteAdi,
                AktifMi = x.AktifMi,
                BolumSayisi = bolumSayilari.GetValueOrDefault(x.Id),
                SubeSayisi = subeSayilari.GetValueOrDefault(x.Id),
                OgrenciSayisi = ogrenciSayilari.GetValueOrDefault(x.Id),
                OgretmenSayisi = ogretmenSayilari.GetValueOrDefault(x.Id),
                DersSayisi = dersSayilari.GetValueOrDefault(x.Id),
                DersAcilimiSayisi = acilimSayilari.GetValueOrDefault(x.Id)
            }).ToList()
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return RedirectToAction("Create", "Universite");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(KurumAdminFormViewModel model)
    {
        return RedirectToAction("Create", "Universite");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var kullanici = await _context.Kullanicilar
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.Rol == UserRoles.Admin);

        if (kullanici is null)
        {
            return NotFound();
        }

        var model = new KurumAdminFormViewModel
        {
            Id = kullanici.Id,
            AdSoyad = kullanici.AdSoyad,
            UserName = kullanici.UserName,
            Email = kullanici.Email,
            AktifMi = kullanici.AktifMi,
            UniversiteId = kullanici.UniversiteId,
            UniversiteAdi = await _context.Universiteler
                .Where(x => x.Id == kullanici.UniversiteId)
                .Select(x => x.Ad)
                .FirstOrDefaultAsync(),
            IsEdit = true
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, KurumAdminFormViewModel model)
    {
        var kullanici = await _context.Kullanicilar
            .FirstOrDefaultAsync(x => x.Id == id && x.Rol == UserRoles.Admin);

        if (kullanici is null)
        {
            return NotFound();
        }

        model.IsEdit = true;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userName = model.UserName.Trim();
        var email = model.Email.Trim().ToLowerInvariant();

        if (await _context.Kullanicilar.AnyAsync(x => x.UserName == userName && x.Id != id))
        {
            ModelState.AddModelError(nameof(model.UserName), "Bu kullanici adi zaten kullaniliyor.");
            return View(model);
        }

        if (await _context.Kullanicilar.AnyAsync(x => x.Email == email && x.Id != id))
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi zaten kullaniliyor.");
            return View(model);
        }

        if (!string.IsNullOrWhiteSpace(model.Password) &&
            !PasswordPolicy.TryValidate(model.Password, out var passwordError))
        {
            ModelState.AddModelError(nameof(model.Password), passwordError);
            return View(model);
        }

        kullanici.AdSoyad = model.AdSoyad.Trim();
        kullanici.UserName = userName;
        kullanici.Email = email;
        kullanici.AktifMi = model.AktifMi;

        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            kullanici.PasswordHash = _passwordHasherService.HashPassword(model.Password);
        }

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Kurum admin hesabi guncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var kullanici = await _context.Kullanicilar
            .FirstOrDefaultAsync(x => x.Id == id && x.Rol == UserRoles.Admin);

        if (kullanici is null)
        {
            return NotFound();
        }

        kullanici.AktifMi = !kullanici.AktifMi;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = kullanici.AktifMi
            ? "Kurum admin hesabi tekrar aktif edildi."
            : "Kurum admin hesabi pasif duruma alindi.";

        return RedirectToAction(nameof(Index));
    }
}
