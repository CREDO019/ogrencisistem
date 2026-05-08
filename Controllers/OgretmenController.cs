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
public class OgretmenController : Controller
{
    private readonly AppDbContext _context;
    private readonly PasswordHasherService _passwordHasherService;
    private readonly ProfilFotografService _profilFotografService;

    public OgretmenController(
        AppDbContext context,
        PasswordHasherService passwordHasherService,
        ProfilFotografService profilFotografService)
    {
        _context = context;
        _passwordHasherService = passwordHasherService;
        _profilFotografService = profilFotografService;
    }

    public async Task<IActionResult> Index(string? arananIsim, string? unvan, int? bolumId)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();

        var query = _context.Ogretmenler
            .Include(x => x.Bolum)
            .AsQueryable();

        if (!isProjectAdmin)
        {
            query = query.Where(x => x.KullaniciId == userId.Value);
        }

        if (!string.IsNullOrWhiteSpace(arananIsim))
        {
            var filtre = arananIsim.Trim();
            query = query.Where(x =>
                x.Ad.Contains(filtre) ||
                x.Soyad.Contains(filtre) ||
                ((x.Ad + " " + x.Soyad).Contains(filtre)));
        }

        if (!string.IsNullOrWhiteSpace(unvan))
        {
            var secilenUnvan = unvan.Trim();
            query = query.Where(x => x.Unvan == secilenUnvan);
        }

        if (bolumId.HasValue && bolumId.Value > 0)
        {
            query = query.Where(x => x.BolumId == bolumId.Value);
        }

        var ogretmenler = await query
            .OrderBy(x => x.Ad)
            .ThenBy(x => x.Soyad)
            .ToListAsync();

        var bolumQuery = _context.Bolumler.AsQueryable();
        if (!isProjectAdmin)
        {
            bolumQuery = bolumQuery.Where(x => x.KullaniciId == userId.Value);
        }

        var bolumListesi = await bolumQuery
            .OrderBy(x => x.Ad)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Ad,
                Selected = bolumId.HasValue && bolumId.Value == x.Id
            })
            .ToListAsync();

        ViewBag.ArananIsim = arananIsim;
        ViewBag.SecilenUnvan = unvan;
        ViewBag.SecilenBolumId = bolumId;
        ViewBag.UnvanListesi = KisiFormSecenekleri.Unvanlar(unvan);
        ViewBag.BolumListesi = bolumListesi;

        return View(ogretmenler);
    }

    public async Task<IActionResult> Details(int id)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();

        var ogretmen = await _context.Ogretmenler
            .Include(x => x.Bolum)
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (ogretmen is null)
        {
            return NotFound();
        }

        return View(ogretmen);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = await FillListsAsync(new OgretmenFormViewModel());
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OgretmenFormViewModel model)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Lutfen formu kontrol ediniz.";
            model = await FillListsAsync(model);
            return View(model);
        }

        var bolum = await _context.Bolumler
            .FirstOrDefaultAsync(x => x.Id == model.BolumId && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (bolum is null)
        {
            TempData["ErrorMessage"] = "Gecerli bir bolum seciniz.";
            ModelState.AddModelError(nameof(model.BolumId), "Gecerli bir bolum seciniz.");
            model = await FillListsAsync(model);
            return View(model);
        }

        var sicilNo = model.SicilNo.Trim();
        var email = model.Email.Trim().ToLowerInvariant();
        var ownerUserId = bolum.KullaniciId;
        var universiteId = bolum.UniversiteId;

        if (await _context.Ogretmenler.AnyAsync(x => x.KullaniciId == ownerUserId && x.SicilNo == sicilNo))
        {
            TempData["ErrorMessage"] = "Bu sicil numarasi zaten kayitli.";
            ModelState.AddModelError(nameof(model.SicilNo), "Bu sicil numarasi zaten kayitli.");
            model = await FillListsAsync(model);
            return View(model);
        }

        if (await _context.Ogretmenler.AnyAsync(x => x.KullaniciId == ownerUserId && x.Email == email))
        {
            TempData["ErrorMessage"] = "Bu e-posta adresi zaten kayitli.";
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi zaten kayitli.");
            model = await FillListsAsync(model);
            return View(model);
        }

        if (string.IsNullOrWhiteSpace(model.KullaniciAdi))
        {
            ModelState.AddModelError(nameof(model.KullaniciAdi), "Kullanici adi zorunludur.");
        }

        if (string.IsNullOrWhiteSpace(model.Sifre))
        {
            ModelState.AddModelError(nameof(model.Sifre), "Sifre zorunludur.");
        }

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Lutfen formu kontrol ediniz.";
            model = await FillListsAsync(model);
            return View(model);
        }

        var kullaniciAdi = model.KullaniciAdi!.Trim();

        if (await _context.Kullanicilar.AnyAsync(x => x.UserName == kullaniciAdi))
        {
            TempData["ErrorMessage"] = "Bu kullanici adi zaten kullaniliyor.";
            ModelState.AddModelError(nameof(model.KullaniciAdi), "Bu kullanici adi zaten kullaniliyor.");
            model = await FillListsAsync(model);
            return View(model);
        }

        if (await _context.Kullanicilar.AnyAsync(x => x.Email == email))
        {
            TempData["ErrorMessage"] = "Bu e-posta adresi hesapta zaten kullaniliyor.";
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi hesapta zaten kullaniliyor.");
            model = await FillListsAsync(model);
            return View(model);
        }

        var uploadResult = await _profilFotografService.SaveAsync(model.ProfilFotografDosya, "ogretmenler");
        if (!uploadResult.Success)
        {
            TempData["ErrorMessage"] = uploadResult.ErrorMessage;
            ModelState.AddModelError(nameof(model.ProfilFotografDosya), uploadResult.ErrorMessage!);
            model = await FillListsAsync(model);
            return View(model);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var ogretmen = new Ogretmen
        {
            Unvan = model.Unvan.Trim(),
            Ad = model.Ad.Trim(),
            Soyad = model.Soyad.Trim(),
            SicilNo = sicilNo,
            Brans = model.Brans.Trim(),
            Email = email,
            Telefon = string.IsNullOrWhiteSpace(model.Telefon) ? null : model.Telefon.Trim(),
            TcKimlikNo = model.TcKimlikNo.Trim(),
            DogumTarihi = model.DogumTarihi,
            DogumYeri = model.DogumYeri.Trim(),
            Cinsiyet = model.Cinsiyet,
            KanGrubu = model.KanGrubu,
            MedeniDurum = model.MedeniDurum,
            MezunUniversite = model.MezunUniversite.Trim(),
            AdresIl = model.AdresIl,
            AdresIlce = model.AdresIlce,
            AdresSemt = null,
            AdresMahalle = null,
            PostaKodu = null,
            AcikAdres = model.AcikAdres.Trim(),
            ProfilFotografUrl = uploadResult.FilePath,
            UniversiteId = universiteId,
            BolumId = bolum.Id,
            KullaniciId = ownerUserId
        };

        _context.Ogretmenler.Add(ogretmen);
        await _context.SaveChangesAsync();

        _context.Kullanicilar.Add(new Kullanici
        {
            AdSoyad = GetTamAd(ogretmen.Unvan, ogretmen.Ad, ogretmen.Soyad),
            UserName = kullaniciAdi,
            Email = email,
            PasswordHash = _passwordHasherService.HashPassword(model.Sifre!),
            Rol = UserRoles.Ogretmen,
            AktifMi = true,
            OlusturmaTarihi = DateTime.Now,
            UniversiteId = universiteId,
            BagliOgretmenId = ogretmen.Id
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["SuccessMessage"] = "Ogretmen eklendi.";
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

        var ogretmen = await _context.Ogretmenler
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (ogretmen is null)
        {
            return NotFound();
        }

        var bagliKullanici = await _context.Kullanicilar
            .FirstOrDefaultAsync(x => x.BagliOgretmenId == ogretmen.Id);

        var model = new OgretmenFormViewModel
        {
            Unvan = ogretmen.Unvan ?? string.Empty,
            Ad = ogretmen.Ad,
            Soyad = ogretmen.Soyad,
            SicilNo = ogretmen.SicilNo,
            Brans = ogretmen.Brans,
            BolumId = ogretmen.BolumId ?? 0,
            Email = ogretmen.Email,
            Telefon = ogretmen.Telefon,
            TcKimlikNo = ogretmen.TcKimlikNo ?? string.Empty,
            DogumTarihi = ogretmen.DogumTarihi,
            DogumYeri = ogretmen.DogumYeri ?? string.Empty,
            Cinsiyet = ogretmen.Cinsiyet ?? string.Empty,
            KanGrubu = ogretmen.KanGrubu ?? string.Empty,
            MedeniDurum = ogretmen.MedeniDurum ?? string.Empty,
            MezunUniversite = ogretmen.MezunUniversite ?? string.Empty,
            AdresIl = ogretmen.AdresIl ?? string.Empty,
            AdresIlce = ogretmen.AdresIlce ?? string.Empty,
            AcikAdres = ogretmen.AcikAdres ?? string.Empty,
            ProfilFotografUrl = ogretmen.ProfilFotografUrl,
            KullaniciAdi = bagliKullanici?.UserName
        };

        model = await FillListsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OgretmenFormViewModel model)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Lutfen formu kontrol ediniz.";
            model = await FillListsAsync(model);
            return View(model);
        }

        var ogretmen = await _context.Ogretmenler
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (ogretmen is null)
        {
            return NotFound();
        }

        var bolum = await _context.Bolumler
            .FirstOrDefaultAsync(x => x.Id == model.BolumId && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (bolum is null)
        {
            TempData["ErrorMessage"] = "Gecerli bir bolum seciniz.";
            ModelState.AddModelError(nameof(model.BolumId), "Gecerli bir bolum seciniz.");
            model = await FillListsAsync(model);
            return View(model);
        }

        var sicilNo = model.SicilNo.Trim();
        var email = model.Email.Trim().ToLowerInvariant();
        var ownerUserId = bolum.KullaniciId;
        var universiteId = bolum.UniversiteId;

        if (await _context.Ogretmenler.AnyAsync(x => x.KullaniciId == ownerUserId && x.SicilNo == sicilNo && x.Id != id))
        {
            TempData["ErrorMessage"] = "Bu sicil numarasi zaten kayitli.";
            ModelState.AddModelError(nameof(model.SicilNo), "Bu sicil numarasi zaten kayitli.");
            model = await FillListsAsync(model);
            return View(model);
        }

        if (await _context.Ogretmenler.AnyAsync(x => x.KullaniciId == ownerUserId && x.Email == email && x.Id != id))
        {
            TempData["ErrorMessage"] = "Bu e-posta adresi zaten kayitli.";
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi zaten kayitli.");
            model = await FillListsAsync(model);
            return View(model);
        }

        var uploadResult = await _profilFotografService.SaveAsync(
            model.ProfilFotografDosya,
            "ogretmenler",
            ogretmen.ProfilFotografUrl);

        if (!uploadResult.Success)
        {
            TempData["ErrorMessage"] = uploadResult.ErrorMessage;
            ModelState.AddModelError(nameof(model.ProfilFotografDosya), uploadResult.ErrorMessage!);
            model = await FillListsAsync(model);
            return View(model);
        }

        ogretmen.Unvan = model.Unvan.Trim();
        ogretmen.Ad = model.Ad.Trim();
        ogretmen.Soyad = model.Soyad.Trim();
        ogretmen.SicilNo = sicilNo;
        ogretmen.Brans = model.Brans.Trim();
        ogretmen.BolumId = bolum.Id;
        ogretmen.KullaniciId = ownerUserId;
        ogretmen.Email = email;
        ogretmen.Telefon = string.IsNullOrWhiteSpace(model.Telefon) ? null : model.Telefon.Trim();
        ogretmen.TcKimlikNo = model.TcKimlikNo.Trim();
        ogretmen.DogumTarihi = model.DogumTarihi;
        ogretmen.DogumYeri = model.DogumYeri.Trim();
        ogretmen.Cinsiyet = model.Cinsiyet;
        ogretmen.KanGrubu = model.KanGrubu;
        ogretmen.MedeniDurum = model.MedeniDurum;
        ogretmen.MezunUniversite = model.MezunUniversite.Trim();
        ogretmen.AdresIl = model.AdresIl;
        ogretmen.AdresIlce = model.AdresIlce;
        ogretmen.AdresSemt = null;
        ogretmen.AdresMahalle = null;
        ogretmen.PostaKodu = null;
        ogretmen.AcikAdres = model.AcikAdres.Trim();
        ogretmen.ProfilFotografUrl = uploadResult.FilePath;
        ogretmen.UniversiteId = universiteId;

        var bagliKullanici = await _context.Kullanicilar
            .FirstOrDefaultAsync(x => x.BagliOgretmenId == ogretmen.Id);

        if (bagliKullanici is not null)
        {
            if (string.IsNullOrWhiteSpace(model.KullaniciAdi))
            {
                TempData["ErrorMessage"] = "Kullanici adi zorunludur.";
                ModelState.AddModelError(nameof(model.KullaniciAdi), "Kullanici adi zorunludur.");
                model = await FillListsAsync(model);
                return View(model);
            }

            var kullaniciAdi = model.KullaniciAdi.Trim();

            if (await _context.Kullanicilar.AnyAsync(x => x.UserName == kullaniciAdi && x.Id != bagliKullanici.Id))
            {
                TempData["ErrorMessage"] = "Bu kullanici adi zaten kullaniliyor.";
                ModelState.AddModelError(nameof(model.KullaniciAdi), "Bu kullanici adi zaten kullaniliyor.");
                model = await FillListsAsync(model);
                return View(model);
            }

            if (await _context.Kullanicilar.AnyAsync(x => x.Email == email && x.Id != bagliKullanici.Id))
            {
                TempData["ErrorMessage"] = "Bu e-posta adresi baska bir hesapta kullaniliyor.";
                ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi baska bir hesapta kullaniliyor.");
                model = await FillListsAsync(model);
                return View(model);
            }

            bagliKullanici.AdSoyad = GetTamAd(ogretmen.Unvan, ogretmen.Ad, ogretmen.Soyad);
            bagliKullanici.UserName = kullaniciAdi;
            bagliKullanici.Email = email;
            bagliKullanici.UniversiteId = universiteId;

            if (!string.IsNullOrWhiteSpace(model.Sifre))
            {
                bagliKullanici.PasswordHash = _passwordHasherService.HashPassword(model.Sifre);
            }
        }
        else if (!string.IsNullOrWhiteSpace(model.KullaniciAdi) || !string.IsNullOrWhiteSpace(model.Sifre))
        {
            if (string.IsNullOrWhiteSpace(model.KullaniciAdi))
            {
                TempData["ErrorMessage"] = "Kullanici adi zorunludur.";
                ModelState.AddModelError(nameof(model.KullaniciAdi), "Kullanici adi zorunludur.");
                model = await FillListsAsync(model);
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.Sifre))
            {
                TempData["ErrorMessage"] = "Sifre zorunludur.";
                ModelState.AddModelError(nameof(model.Sifre), "Sifre zorunludur.");
                model = await FillListsAsync(model);
                return View(model);
            }

            var kullaniciAdi = model.KullaniciAdi.Trim();

            if (await _context.Kullanicilar.AnyAsync(x => x.UserName == kullaniciAdi))
            {
                TempData["ErrorMessage"] = "Bu kullanici adi zaten kullaniliyor.";
                ModelState.AddModelError(nameof(model.KullaniciAdi), "Bu kullanici adi zaten kullaniliyor.");
                model = await FillListsAsync(model);
                return View(model);
            }

            if (await _context.Kullanicilar.AnyAsync(x => x.Email == email))
            {
                TempData["ErrorMessage"] = "Bu e-posta adresi hesapta zaten kullaniliyor.";
                ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi hesapta zaten kullaniliyor.");
                model = await FillListsAsync(model);
                return View(model);
            }

            _context.Kullanicilar.Add(new Kullanici
            {
                AdSoyad = GetTamAd(ogretmen.Unvan, ogretmen.Ad, ogretmen.Soyad),
                UserName = kullaniciAdi,
                Email = email,
                PasswordHash = _passwordHasherService.HashPassword(model.Sifre),
                Rol = UserRoles.Ogretmen,
                AktifMi = true,
                OlusturmaTarihi = DateTime.Now,
                UniversiteId = universiteId,
                BagliOgretmenId = ogretmen.Id
            });
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Ogretmen guncellendi.";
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

        var ogretmen = await _context.Ogretmenler
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (ogretmen is null)
        {
            TempData["ErrorMessage"] = "Ogretmen bulunamadi.";
            return RedirectToAction(nameof(Index));
        }

        var bagliKullanici = await _context.Kullanicilar
            .FirstOrDefaultAsync(x => x.BagliOgretmenId == ogretmen.Id);

        if (bagliKullanici is not null)
        {
            _context.Kullanicilar.Remove(bagliKullanici);
        }

        _context.Ogretmenler.Remove(ogretmen);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Ogretmen silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<OgretmenFormViewModel> FillListsAsync(OgretmenFormViewModel model)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return model;
        }

        var isProjectAdmin = User.IsProjectAdmin();
        var bolumQuery = _context.Bolumler.AsQueryable();
        if (!isProjectAdmin)
        {
            bolumQuery = bolumQuery.Where(x => x.KullaniciId == userId.Value);
        }

        model.BolumListesi = await bolumQuery
            .OrderBy(x => x.Ad)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Ad
            })
            .ToListAsync();

        model.UnvanListesi = KisiFormSecenekleri.Unvanlar(model.Unvan);
        model.CinsiyetListesi = KisiFormSecenekleri.Cinsiyetler(model.Cinsiyet);
        model.KanGrubuListesi = KisiFormSecenekleri.KanGruplari(model.KanGrubu);
        model.MedeniDurumListesi = KisiFormSecenekleri.MedeniDurumlar(model.MedeniDurum);

        return model;
    }

    private static string GetTamAd(string? unvan, string ad, string soyad)
    {
        return string.IsNullOrWhiteSpace(unvan) ? $"{ad} {soyad}" : $"{unvan} {ad} {soyad}";
    }

    private int? GetUserId()
    {
        return HttpContext.Session.GetInt32(SessionKeys.UserId);
    }
}
