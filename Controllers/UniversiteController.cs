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
public class UniversiteController : Controller
{
    private readonly AppDbContext _context;
    private readonly PasswordHasherService _passwordHasherService;

    public UniversiteController(AppDbContext context, PasswordHasherService passwordHasherService)
    {
        _context = context;
        _passwordHasherService = passwordHasherService;
    }

    public async Task<IActionResult> Index(string? arama)
    {
        var query = _context.Universiteler.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var term = arama.Trim();
            query = query.Where(x =>
                x.Ad.Contains(term) ||
                (x.KisaAd != null && x.KisaAd.Contains(term)) ||
                (x.AdresIl != null && x.AdresIl.Contains(term)));
        }

        var universiteler = await query
            .OrderBy(x => x.Ad)
            .Select(x => new
            {
                x.Id,
                x.Ad,
                x.KisaAd,
                x.WebAdresi,
                x.AdresIl,
                x.AktifMi,
                x.RektorAdiSoyadi,
                x.LogoUrl
            })
            .ToListAsync();

        var ids = universiteler.Select(x => x.Id).ToList();

        var anaAdminler = await _context.Kullanicilar
            .Where(x => x.UniversiteId.HasValue && ids.Contains(x.UniversiteId.Value) && x.Rol == UserRoles.Admin && x.BirincilAdminMi)
            .Select(x => new { x.UniversiteId, x.AdSoyad, x.UserName })
            .ToListAsync();

        var adminMap = anaAdminler
            .Where(x => x.UniversiteId.HasValue)
            .GroupBy(x => x.UniversiteId!.Value)
            .ToDictionary(x => x.Key, x => x.First());

        var adminSayilari = await _context.Kullanicilar
            .Where(x => x.UniversiteId.HasValue && ids.Contains(x.UniversiteId.Value) && x.Rol == UserRoles.Admin)
            .GroupBy(x => x.UniversiteId!.Value)
            .Select(x => new { x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        var fakulteSayilari = await _context.Fakulteler
            .Where(x => ids.Contains(x.UniversiteId))
            .GroupBy(x => x.UniversiteId)
            .Select(x => new { x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        var bolumSayilari = await _context.Bolumler
            .Where(x => x.UniversiteId.HasValue && ids.Contains(x.UniversiteId.Value))
            .GroupBy(x => x.UniversiteId!.Value)
            .Select(x => new { x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        var ogrenciSayilari = await _context.Ogrenciler
            .Where(x => x.UniversiteId.HasValue && ids.Contains(x.UniversiteId.Value))
            .GroupBy(x => x.UniversiteId!.Value)
            .Select(x => new { x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        var ogretmenSayilari = await _context.Ogretmenler
            .Where(x => x.UniversiteId.HasValue && ids.Contains(x.UniversiteId.Value))
            .GroupBy(x => x.UniversiteId!.Value)
            .Select(x => new { x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        var model = new UniversiteIndexViewModel
        {
            Arama = arama,
            ToplamUniversite = universiteler.Count,
            AktifUniversite = universiteler.Count(x => x.AktifMi),
            ToplamFakulte = fakulteSayilari.Values.Sum(),
            Universiteler = universiteler.Select(x => new UniversiteListItemViewModel
            {
                Id = x.Id,
                Ad = x.Ad,
                KisaAd = x.KisaAd,
                WebAdresi = x.WebAdresi,
                AdresIl = x.AdresIl,
                AktifMi = x.AktifMi,
                RektorAdiSoyadi = x.RektorAdiSoyadi,
                LogoUrl = x.LogoUrl,
                AnaAdminAdSoyad = adminMap.GetValueOrDefault(x.Id)?.AdSoyad,
                AnaAdminUserName = adminMap.GetValueOrDefault(x.Id)?.UserName,
                AdminSayisi = adminSayilari.GetValueOrDefault(x.Id),
                FakulteSayisi = fakulteSayilari.GetValueOrDefault(x.Id),
                BolumSayisi = bolumSayilari.GetValueOrDefault(x.Id),
                OgrenciSayisi = ogrenciSayilari.GetValueOrDefault(x.Id),
                OgretmenSayisi = ogretmenSayilari.GetValueOrDefault(x.Id)
            }).ToList()
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new UniversiteFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UniversiteFormViewModel model)
    {
        ValidateUniversityModel(model, isEdit: false);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var universiteAdi = model.Ad.Trim();
        var kisaAd = string.IsNullOrWhiteSpace(model.KisaAd) ? null : model.KisaAd.Trim();
        var adminUserName = model.AdminUserName!.Trim();
        var adminEmail = model.AdminEmail!.Trim().ToLowerInvariant();

        if (await _context.Universiteler.AnyAsync(x => x.Ad == universiteAdi))
        {
            ModelState.AddModelError(nameof(model.Ad), "Bu universite adi zaten kayitli.");
        }

        if (!string.IsNullOrWhiteSpace(kisaAd) && await _context.Universiteler.AnyAsync(x => x.KisaAd == kisaAd))
        {
            ModelState.AddModelError(nameof(model.KisaAd), "Bu kisa ad zaten kayitli.");
        }

        if (await _context.Kullanicilar.AnyAsync(x => x.UserName == adminUserName))
        {
            ModelState.AddModelError(nameof(model.AdminUserName), "Bu kullanici adi zaten kullaniliyor.");
        }

        if (await _context.Kullanicilar.AnyAsync(x => x.Email == adminEmail))
        {
            ModelState.AddModelError(nameof(model.AdminEmail), "Bu e-posta adresi zaten kullaniliyor.");
        }

        if (!PasswordPolicy.TryValidate(model.AdminPassword, out var passwordError))
        {
            ModelState.AddModelError(nameof(model.AdminPassword), passwordError);
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var universite = new Universite
        {
            Ad = universiteAdi,
            KisaAd = kisaAd,
            WebAdresi = Normalize(model.WebAdresi),
            KurumsalEposta = Normalize(model.KurumsalEposta),
            Telefon = Normalize(model.Telefon),
            RektorlukTelefonu = Normalize(model.RektorlukTelefonu),
            OgrenciIsleriTelefonu = Normalize(model.OgrenciIsleriTelefonu),
            RektorAdiSoyadi = Normalize(model.RektorAdiSoyadi),
            AdresIl = Normalize(model.AdresIl),
            AdresIlce = Normalize(model.AdresIlce),
            PostaKodu = Normalize(model.PostaKodu),
            AcikAdres = Normalize(model.AcikAdres),
            LogoUrl = Normalize(model.LogoUrl),
            KurulusYili = model.KurulusYili,
            AktifMi = model.AktifMi,
            OlusturmaTarihi = DateTime.Now
        };

        _context.Universiteler.Add(universite);
        await _context.SaveChangesAsync();

        _context.Kullanicilar.Add(new Kullanici
        {
            AdSoyad = model.AdminAdSoyad!.Trim(),
            UserName = adminUserName,
            Email = adminEmail,
            PasswordHash = _passwordHasherService.HashPassword(model.AdminPassword!),
            OlusturmaTarihi = DateTime.Now,
            Rol = UserRoles.Admin,
            AktifMi = true,
            UniversiteId = universite.Id,
            BirincilAdminMi = true
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["SuccessMessage"] = "Universite ve ana admin hesabi olusturuldu.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var universite = await _context.Universiteler
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (universite is null)
        {
            return NotFound();
        }

        var anaAdmin = await _context.Kullanicilar
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UniversiteId == id && x.Rol == UserRoles.Admin && x.BirincilAdminMi);

        var model = new UniversiteFormViewModel
        {
            Id = universite.Id,
            Ad = universite.Ad,
            KisaAd = universite.KisaAd,
            WebAdresi = universite.WebAdresi,
            KurumsalEposta = universite.KurumsalEposta,
            Telefon = universite.Telefon,
            RektorlukTelefonu = universite.RektorlukTelefonu,
            OgrenciIsleriTelefonu = universite.OgrenciIsleriTelefonu,
            RektorAdiSoyadi = universite.RektorAdiSoyadi,
            AdresIl = universite.AdresIl,
            AdresIlce = universite.AdresIlce,
            PostaKodu = universite.PostaKodu,
            AcikAdres = universite.AcikAdres,
            LogoUrl = universite.LogoUrl,
            KurulusYili = universite.KurulusYili,
            AktifMi = universite.AktifMi,
            IsEdit = true,
            AdminAdSoyad = anaAdmin?.AdSoyad,
            AdminUserName = anaAdmin?.UserName,
            AdminEmail = anaAdmin?.Email
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UniversiteFormViewModel model)
    {
        var universite = await _context.Universiteler
            .FirstOrDefaultAsync(x => x.Id == id);

        if (universite is null)
        {
            return NotFound();
        }

        var anaAdmin = await _context.Kullanicilar
            .FirstOrDefaultAsync(x => x.UniversiteId == id && x.Rol == UserRoles.Admin && x.BirincilAdminMi);

        ValidateUniversityModel(model, isEdit: true);
        model.IsEdit = true;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var universiteAdi = model.Ad.Trim();
        var kisaAd = string.IsNullOrWhiteSpace(model.KisaAd) ? null : model.KisaAd.Trim();
        var adminUserName = model.AdminUserName!.Trim();
        var adminEmail = model.AdminEmail!.Trim().ToLowerInvariant();

        if (await _context.Universiteler.AnyAsync(x => x.Ad == universiteAdi && x.Id != id))
        {
            ModelState.AddModelError(nameof(model.Ad), "Bu universite adi zaten kayitli.");
        }

        if (!string.IsNullOrWhiteSpace(kisaAd) &&
            await _context.Universiteler.AnyAsync(x => x.KisaAd == kisaAd && x.Id != id))
        {
            ModelState.AddModelError(nameof(model.KisaAd), "Bu kisa ad zaten kayitli.");
        }

        if (anaAdmin is not null)
        {
            if (await _context.Kullanicilar.AnyAsync(x => x.UserName == adminUserName && x.Id != anaAdmin.Id))
            {
                ModelState.AddModelError(nameof(model.AdminUserName), "Bu kullanici adi zaten kullaniliyor.");
            }

            if (await _context.Kullanicilar.AnyAsync(x => x.Email == adminEmail && x.Id != anaAdmin.Id))
            {
                ModelState.AddModelError(nameof(model.AdminEmail), "Bu e-posta adresi zaten kullaniliyor.");
            }
        }

        if (!string.IsNullOrWhiteSpace(model.AdminPassword) &&
            !PasswordPolicy.TryValidate(model.AdminPassword, out var passwordError))
        {
            ModelState.AddModelError(nameof(model.AdminPassword), passwordError);
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        universite.Ad = universiteAdi;
        universite.KisaAd = kisaAd;
        universite.WebAdresi = Normalize(model.WebAdresi);
        universite.KurumsalEposta = Normalize(model.KurumsalEposta);
        universite.Telefon = Normalize(model.Telefon);
        universite.RektorlukTelefonu = Normalize(model.RektorlukTelefonu);
        universite.OgrenciIsleriTelefonu = Normalize(model.OgrenciIsleriTelefonu);
        universite.RektorAdiSoyadi = Normalize(model.RektorAdiSoyadi);
        universite.AdresIl = Normalize(model.AdresIl);
        universite.AdresIlce = Normalize(model.AdresIlce);
        universite.PostaKodu = Normalize(model.PostaKodu);
        universite.AcikAdres = Normalize(model.AcikAdres);
        universite.LogoUrl = Normalize(model.LogoUrl);
        universite.KurulusYili = model.KurulusYili;
        universite.AktifMi = model.AktifMi;

        if (anaAdmin is not null)
        {
            anaAdmin.AdSoyad = model.AdminAdSoyad!.Trim();
            anaAdmin.UserName = adminUserName;
            anaAdmin.Email = adminEmail;
            anaAdmin.AktifMi = model.AktifMi;

            if (!string.IsNullOrWhiteSpace(model.AdminPassword))
            {
                anaAdmin.PasswordHash = _passwordHasherService.HashPassword(model.AdminPassword);
            }
        }

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Universite bilgileri guncellendi.";
        return RedirectToAction(nameof(Index));
    }

    private void ValidateUniversityModel(UniversiteFormViewModel model, bool isEdit)
    {
        if (string.IsNullOrWhiteSpace(model.AdminAdSoyad))
        {
            ModelState.AddModelError(nameof(model.AdminAdSoyad), "Ana admin ad soyad zorunludur.");
        }

        if (string.IsNullOrWhiteSpace(model.AdminUserName))
        {
            ModelState.AddModelError(nameof(model.AdminUserName), "Ana admin kullanici adi zorunludur.");
        }

        if (string.IsNullOrWhiteSpace(model.AdminEmail))
        {
            ModelState.AddModelError(nameof(model.AdminEmail), "Ana admin e-posta zorunludur.");
        }

        if (!isEdit)
        {
            if (string.IsNullOrWhiteSpace(model.AdminPassword))
            {
                ModelState.AddModelError(nameof(model.AdminPassword), "Ana admin sifresi zorunludur.");
            }

            if (string.IsNullOrWhiteSpace(model.AdminConfirmPassword))
            {
                ModelState.AddModelError(nameof(model.AdminConfirmPassword), "Ana admin sifre tekrari zorunludur.");
            }
        }
    }

    private static string? Normalize(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
