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

    public async Task<IActionResult> Index(string? arama, string? durum, int? universiteId)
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

        if (universiteId.HasValue && universiteId.Value > 0)
        {
            query = query.Where(x => x.UniversiteId == universiteId.Value);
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
                x.BirincilAdminMi,
                x.UniversiteId,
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
            UniversiteId = universiteId,
            ToplamAdmin = adminler.Count,
            AktifAdmin = adminler.Count(x => x.AktifMi),
            PasifAdmin = adminler.Count(x => !x.AktifMi),
            UniversiteListesi = await GetUniversiteListAsync(universiteId),
            Adminler = adminler.Select(x => new KurumAdminListItemViewModel
            {
                Id = x.Id,
                AdSoyad = x.AdSoyad,
                UserName = x.UserName,
                Email = x.Email,
                UniversiteAdi = x.UniversiteAdi,
                AktifMi = x.AktifMi,
                BirincilAdminMi = x.BirincilAdminMi,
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
    public async Task<IActionResult> Create()
    {
        return View(new KurumAdminFormViewModel
        {
            UniversiteListesi = await GetUniversiteListAsync(null)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(KurumAdminFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.UniversiteListesi = await GetUniversiteListAsync(model.UniversiteId);
            return View(model);
        }

        if (!await _context.Universiteler.AnyAsync(x => x.Id == model.UniversiteId))
        {
            ModelState.AddModelError(nameof(model.UniversiteId), "Gecerli bir universite seciniz.");
        }

        var userName = model.UserName.Trim();
        var email = model.Email.Trim().ToLowerInvariant();

        if (await _context.Kullanicilar.AnyAsync(x => x.UserName == userName))
        {
            ModelState.AddModelError(nameof(model.UserName), "Bu kullanici adi zaten kullaniliyor.");
        }

        if (await _context.Kullanicilar.AnyAsync(x => x.Email == email))
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi zaten kullaniliyor.");
        }

        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "Sifre zorunludur.");
        }
        else if (!PasswordPolicy.TryValidate(model.Password, out var passwordError))
        {
            ModelState.AddModelError(nameof(model.Password), passwordError);
        }

        if (!ModelState.IsValid)
        {
            model.UniversiteListesi = await GetUniversiteListAsync(model.UniversiteId);
            return View(model);
        }

        _context.Kullanicilar.Add(new Kullanici
        {
            AdSoyad = model.AdSoyad.Trim(),
            UserName = userName,
            Email = email,
            PasswordHash = _passwordHasherService.HashPassword(model.Password!),
            AktifMi = model.AktifMi,
            OlusturmaTarihi = DateTime.Now,
            Rol = UserRoles.Admin,
            UniversiteId = model.UniversiteId,
            BirincilAdminMi = false
        });

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Ogrenci isleri hesabi olusturuldu.";
        return RedirectToAction(nameof(Index), new { universiteId = model.UniversiteId });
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
            BirincilAdminMi = kullanici.BirincilAdminMi,
            UniversiteAdi = await _context.Universiteler
                .Where(x => x.Id == kullanici.UniversiteId)
                .Select(x => x.Ad)
                .FirstOrDefaultAsync(),
            UniversiteListesi = await GetUniversiteListAsync(kullanici.UniversiteId),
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
            model.UniversiteListesi = await GetUniversiteListAsync(kullanici.UniversiteId);
            model.UniversiteAdi = await GetUniversiteAdiAsync(kullanici.UniversiteId);
            return View(model);
        }

        var userName = model.UserName.Trim();
        var email = model.Email.Trim().ToLowerInvariant();

        if (await _context.Kullanicilar.AnyAsync(x => x.UserName == userName && x.Id != id))
        {
            ModelState.AddModelError(nameof(model.UserName), "Bu kullanici adi zaten kullaniliyor.");
            model.UniversiteListesi = await GetUniversiteListAsync(kullanici.UniversiteId);
            model.UniversiteAdi = await GetUniversiteAdiAsync(kullanici.UniversiteId);
            return View(model);
        }

        if (await _context.Kullanicilar.AnyAsync(x => x.Email == email && x.Id != id))
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi zaten kullaniliyor.");
            model.UniversiteListesi = await GetUniversiteListAsync(kullanici.UniversiteId);
            model.UniversiteAdi = await GetUniversiteAdiAsync(kullanici.UniversiteId);
            return View(model);
        }

        if (!string.IsNullOrWhiteSpace(model.Password) &&
            !PasswordPolicy.TryValidate(model.Password, out var passwordError))
        {
            ModelState.AddModelError(nameof(model.Password), passwordError);
            model.UniversiteListesi = await GetUniversiteListAsync(kullanici.UniversiteId);
            model.UniversiteAdi = await GetUniversiteAdiAsync(kullanici.UniversiteId);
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

    private async Task<List<SelectListItem>> GetUniversiteListAsync(int? selectedId)
    {
        return await _context.Universiteler
            .AsNoTracking()
            .OrderBy(x => x.Ad)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Ad,
                Selected = selectedId.HasValue && selectedId.Value == x.Id
            })
            .ToListAsync();
    }

    private Task<string?> GetUniversiteAdiAsync(int? universiteId)
    {
        return _context.Universiteler
            .Where(x => x.Id == universiteId)
            .Select(x => x.Ad)
            .FirstOrDefaultAsync();
    }
}
