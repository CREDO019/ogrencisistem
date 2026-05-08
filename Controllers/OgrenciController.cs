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
public class OgrenciController : Controller
{
    private readonly AppDbContext _context;
    private readonly PasswordHasherService _passwordHasherService;
    private readonly ProfilFotografService _profilFotografService;

    public OgrenciController(
        AppDbContext context,
        PasswordHasherService passwordHasherService,
        ProfilFotografService profilFotografService)
    {
        _context = context;
        _passwordHasherService = passwordHasherService;
        _profilFotografService = profilFotografService;
    }

    public async Task<IActionResult> Index(string? arananIsim, string? numara, int? bolumId, int? subeId)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();

        var query = _context.Ogrenciler
            .Include(x => x.Sube)
            .ThenInclude(x => x!.Bolum)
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
                (x.Ad + " " + x.Soyad).Contains(filtre));
        }

        if (!string.IsNullOrWhiteSpace(numara))
        {
            var filtre = numara.Trim();
            query = query.Where(x => x.Numara.Contains(filtre));
        }

        if (bolumId.HasValue && bolumId.Value > 0)
        {
            query = query.Where(x => x.Sube != null && x.Sube.BolumId == bolumId.Value);
        }

        if (subeId.HasValue && subeId.Value > 0)
        {
            query = query.Where(x => x.SubeId == subeId.Value);
        }

        var ogrenciler = await query
            .OrderBy(x => x.Ad)
            .ThenBy(x => x.Soyad)
            .ToListAsync();

        ViewBag.ArananIsim = arananIsim;
        ViewBag.Numara = numara;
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
        var subeQuery = _context.Subeler.AsQueryable();
        if (!isProjectAdmin)
        {
            subeQuery = subeQuery.Where(x => x.KullaniciId == userId.Value);
        }

        ViewBag.SubeListesi = await subeQuery
            .Where(x => !bolumId.HasValue || bolumId.Value == 0 || x.BolumId == bolumId.Value)
            .OrderBy(x => x.Bolum.Ad)
            .ThenBy(x => x.SinifSeviyesi)
            .ThenBy(x => x.SubeKodu)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Bolum.Ad + " / " + x.SinifSeviyesi + "-" + x.SubeKodu,
                Selected = subeId.HasValue && subeId.Value == x.Id
            })
            .ToListAsync();

        return View(ogrenciler);
    }

    public async Task<IActionResult> Details(int id)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var isProjectAdmin = User.IsProjectAdmin();

        var ogrenci = await _context.Ogrenciler
            .Include(x => x.Sube)
            .ThenInclude(x => x!.Bolum)
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (ogrenci is null)
        {
            return NotFound();
        }

        var notQuery = _context.Notlar
            .Include(x => x.DersAcilimi)
            .ThenInclude(x => x.Ders)
            .Where(x => x.OgrenciId == id);

        if (!isProjectAdmin)
        {
            notQuery = notQuery.Where(x => x.KullaniciId == userId.Value);
        }

        var notlar = await notQuery.OrderBy(x => x.DersAcilimi.Ders.DersKodu).ToListAsync();

        ViewBag.Notlar = notlar;
        ViewBag.ToplamDers = notlar.Count;
        ViewBag.GecenDers = notlar.Count(x => x.GectiMi);
        ViewBag.GenelOrtalama = notlar.Count == 0 ? 0 : Math.Round(notlar.Average(x => x.Ortalama), 2);

        return View(ogrenci);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = await FillListsAsync(new OgrenciFormViewModel());
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OgrenciFormViewModel model)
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

        var sube = await _context.Subeler
            .Include(x => x.Bolum)
            .FirstOrDefaultAsync(x => x.Id == model.SubeId && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (sube is null)
        {
            ModelState.AddModelError(nameof(model.SubeId), "Gecerli bir sube seciniz.");
            model = await FillListsAsync(model);
            return View(model);
        }

        var ownerUserId = sube.KullaniciId;
        var universiteId = sube.UniversiteId ?? sube.Bolum.UniversiteId;
        var numaraVarMi = await _context.Ogrenciler
            .AnyAsync(x => x.KullaniciId == ownerUserId && x.Numara == model.Numara.Trim());

        if (numaraVarMi)
        {
            ModelState.AddModelError(nameof(model.Numara), "Bu ogrenci numarasi zaten kayitli.");
            model = await FillListsAsync(model);
            return View(model);
        }

        if (string.IsNullOrWhiteSpace(model.HesapEmail))
        {
            ModelState.AddModelError(nameof(model.HesapEmail), "Hesap e-postasi zorunludur.");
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
            model = await FillListsAsync(model);
            return View(model);
        }

        var hesapEmail = model.HesapEmail!.Trim().ToLowerInvariant();
        var kullaniciAdi = model.KullaniciAdi!.Trim();

        if (await _context.Kullanicilar.AnyAsync(x => x.UserName == kullaniciAdi))
        {
            ModelState.AddModelError(nameof(model.KullaniciAdi), "Bu kullanici adi zaten kullaniliyor.");
            model = await FillListsAsync(model);
            return View(model);
        }

        if (await _context.Kullanicilar.AnyAsync(x => x.Email == hesapEmail))
        {
            ModelState.AddModelError(nameof(model.HesapEmail), "Bu e-posta adresi zaten kullaniliyor.");
            model = await FillListsAsync(model);
            return View(model);
        }

        var uploadResult = await _profilFotografService.SaveAsync(model.ProfilFotografDosya, "ogrenciler");
        if (!uploadResult.Success)
        {
            ModelState.AddModelError(nameof(model.ProfilFotografDosya), uploadResult.ErrorMessage!);
            model = await FillListsAsync(model);
            return View(model);
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var ogrenci = new Ogrenci
        {
            Ad = model.Ad.Trim(),
            Soyad = model.Soyad.Trim(),
            Numara = model.Numara.Trim(),
            SubeId = sube.Id,
            Bolum = sube.Bolum.Ad,
            Sinif = sube.SinifSeviyesi,
            ProfilFotografUrl = uploadResult.FilePath,
            TcKimlikNo = model.TcKimlikNo.Trim(),
            DogumTarihi = model.DogumTarihi,
            DogumYeri = model.DogumYeri.Trim(),
            Cinsiyet = model.Cinsiyet,
            KanGrubu = model.KanGrubu,
            MedeniDurum = model.MedeniDurum,
            AdresIl = model.AdresIl,
            AdresIlce = model.AdresIlce,
            AdresSemt = null,
            AdresMahalle = null,
            PostaKodu = null,
            AcikAdres = model.AcikAdres.Trim(),
            UniversiteId = universiteId,
            KullaniciId = ownerUserId
        };

        _context.Ogrenciler.Add(ogrenci);
        await _context.SaveChangesAsync();

        _context.Kullanicilar.Add(new Kullanici
        {
            AdSoyad = ogrenci.Ad + " " + ogrenci.Soyad,
            UserName = kullaniciAdi,
            Email = hesapEmail,
            PasswordHash = _passwordHasherService.HashPassword(model.Sifre!),
            Rol = UserRoles.Ogrenci,
            AktifMi = true,
            OlusturmaTarihi = DateTime.Now,
            UniversiteId = universiteId,
            BagliOgrenciId = ogrenci.Id
        });

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["SuccessMessage"] = "Ogrenci eklendi.";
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

        var ogrenci = await _context.Ogrenciler
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (ogrenci is null)
        {
            return NotFound();
        }

        var model = new OgrenciFormViewModel
        {
            Ad = ogrenci.Ad,
            Soyad = ogrenci.Soyad,
            Numara = ogrenci.Numara,
            SubeId = ogrenci.SubeId ?? 0,
            ProfilFotografUrl = ogrenci.ProfilFotografUrl,
            TcKimlikNo = ogrenci.TcKimlikNo ?? string.Empty,
            DogumTarihi = ogrenci.DogumTarihi,
            DogumYeri = ogrenci.DogumYeri ?? string.Empty,
            Cinsiyet = ogrenci.Cinsiyet ?? string.Empty,
            KanGrubu = ogrenci.KanGrubu ?? string.Empty,
            MedeniDurum = ogrenci.MedeniDurum ?? string.Empty,
            AdresIl = ogrenci.AdresIl ?? string.Empty,
            AdresIlce = ogrenci.AdresIlce ?? string.Empty,
            AcikAdres = ogrenci.AcikAdres ?? string.Empty
        };

        var bagliKullanici = await _context.Kullanicilar
            .FirstOrDefaultAsync(x => x.BagliOgrenciId == ogrenci.Id);

        if (bagliKullanici is not null)
        {
            model.HesapEmail = bagliKullanici.Email;
            model.KullaniciAdi = bagliKullanici.UserName;
        }

        model = await FillListsAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OgrenciFormViewModel model)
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

        var ogrenci = await _context.Ogrenciler
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (ogrenci is null)
        {
            return NotFound();
        }

        var sube = await _context.Subeler
            .Include(x => x.Bolum)
            .FirstOrDefaultAsync(x => x.Id == model.SubeId && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (sube is null)
        {
            ModelState.AddModelError(nameof(model.SubeId), "Gecerli bir sube seciniz.");
            model = await FillListsAsync(model);
            return View(model);
        }

        var ownerUserId = sube.KullaniciId;
        var universiteId = sube.UniversiteId ?? sube.Bolum.UniversiteId;
        var numaraVarMi = await _context.Ogrenciler
            .AnyAsync(x => x.KullaniciId == ownerUserId && x.Numara == model.Numara.Trim() && x.Id != id);

        if (numaraVarMi)
        {
            ModelState.AddModelError(nameof(model.Numara), "Bu ogrenci numarasi zaten kayitli.");
            model = await FillListsAsync(model);
            return View(model);
        }

        var uploadResult = await _profilFotografService.SaveAsync(
            model.ProfilFotografDosya,
            "ogrenciler",
            ogrenci.ProfilFotografUrl);

        if (!uploadResult.Success)
        {
            ModelState.AddModelError(nameof(model.ProfilFotografDosya), uploadResult.ErrorMessage!);
            model = await FillListsAsync(model);
            return View(model);
        }

        ogrenci.Ad = model.Ad.Trim();
        ogrenci.Soyad = model.Soyad.Trim();
        ogrenci.Numara = model.Numara.Trim();
        ogrenci.SubeId = sube.Id;
        ogrenci.Bolum = sube.Bolum.Ad;
        ogrenci.Sinif = sube.SinifSeviyesi;
        ogrenci.KullaniciId = ownerUserId;
        ogrenci.ProfilFotografUrl = uploadResult.FilePath;
        ogrenci.TcKimlikNo = model.TcKimlikNo.Trim();
        ogrenci.DogumTarihi = model.DogumTarihi;
        ogrenci.DogumYeri = model.DogumYeri.Trim();
        ogrenci.Cinsiyet = model.Cinsiyet;
        ogrenci.KanGrubu = model.KanGrubu;
        ogrenci.MedeniDurum = model.MedeniDurum;
        ogrenci.AdresIl = model.AdresIl;
        ogrenci.AdresIlce = model.AdresIlce;
        ogrenci.AdresSemt = null;
        ogrenci.AdresMahalle = null;
        ogrenci.PostaKodu = null;
        ogrenci.AcikAdres = model.AcikAdres.Trim();
        ogrenci.UniversiteId = universiteId;

        var bagliKullanici = await _context.Kullanicilar
            .FirstOrDefaultAsync(x => x.BagliOgrenciId == ogrenci.Id);

        if (bagliKullanici is not null)
        {
            if (string.IsNullOrWhiteSpace(model.HesapEmail) || string.IsNullOrWhiteSpace(model.KullaniciAdi))
            {
                ModelState.AddModelError(string.Empty, "Bagli hesap icin e-posta ve kullanici adi zorunludur.");
                model = await FillListsAsync(model);
                return View(model);
            }

            var hesapEmail = model.HesapEmail.Trim().ToLowerInvariant();
            var kullaniciAdi = model.KullaniciAdi.Trim();

            if (await _context.Kullanicilar.AnyAsync(x => x.Email == hesapEmail && x.Id != bagliKullanici.Id))
            {
                ModelState.AddModelError(nameof(model.HesapEmail), "Bu e-posta adresi zaten kullaniliyor.");
                model = await FillListsAsync(model);
                return View(model);
            }

            if (await _context.Kullanicilar.AnyAsync(x => x.UserName == kullaniciAdi && x.Id != bagliKullanici.Id))
            {
                ModelState.AddModelError(nameof(model.KullaniciAdi), "Bu kullanici adi zaten kullaniliyor.");
                model = await FillListsAsync(model);
                return View(model);
            }

            bagliKullanici.AdSoyad = ogrenci.Ad + " " + ogrenci.Soyad;
            bagliKullanici.Email = hesapEmail;
            bagliKullanici.UserName = kullaniciAdi;
            bagliKullanici.UniversiteId = universiteId;

            if (!string.IsNullOrWhiteSpace(model.Sifre))
            {
                bagliKullanici.PasswordHash = _passwordHasherService.HashPassword(model.Sifre);
            }
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Ogrenci guncellendi.";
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

        var ogrenci = await _context.Ogrenciler
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (ogrenci is null)
        {
            return NotFound();
        }

        var bagliKullanici = await _context.Kullanicilar
            .FirstOrDefaultAsync(x => x.BagliOgrenciId == ogrenci.Id);

        if (bagliKullanici is not null)
        {
            _context.Kullanicilar.Remove(bagliKullanici);
        }

        _context.Ogrenciler.Remove(ogrenci);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Ogrenci silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<OgrenciFormViewModel> FillListsAsync(OgrenciFormViewModel model)
    {
        var userId = GetUserId();
        if (!userId.HasValue)
        {
            return model;
        }

        var isProjectAdmin = User.IsProjectAdmin();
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

        model.CinsiyetListesi = KisiFormSecenekleri.Cinsiyetler(model.Cinsiyet);
        model.KanGrubuListesi = KisiFormSecenekleri.KanGruplari(model.KanGrubu);
        model.MedeniDurumListesi = KisiFormSecenekleri.MedeniDurumlar(model.MedeniDurum);

        return model;
    }

    private int? GetUserId()
    {
        return HttpContext.Session.GetInt32(SessionKeys.UserId);
    }
}
