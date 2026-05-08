using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Filters;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.ViewModels;

namespace OgrenciDersYonetim.Controllers;

[Authorize]
[SessionAuthorize]
public class ProfilController : Controller
{
    private readonly AppDbContext _context;

    public ProfilController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = HttpContext.Session.GetInt32(SessionKeys.UserId);
        if (!userId.HasValue)
        {
            return RedirectToAction("Login", "Account");
        }

        var kullanici = await _context.Kullanicilar
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == userId.Value);

        if (kullanici is null)
        {
            return NotFound();
        }

        var model = new ProfilViewModel
        {
            AdSoyad = kullanici.AdSoyad,
            UserName = kullanici.UserName,
            Email = kullanici.Email,
            Rol = kullanici.Rol,
            AktifMi = kullanici.AktifMi,
            OlusturmaTarihi = kullanici.OlusturmaTarihi
        };

        if (kullanici.Rol == UserRoles.Ogretmen && kullanici.BagliOgretmenId.HasValue)
        {
            var ogretmen = await _context.Ogretmenler
                .Include(x => x.Bolum)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == kullanici.BagliOgretmenId.Value);

            if (ogretmen is not null)
            {
                var acilimIds = await _context.DersAcilimlari
                    .Where(x => x.OgretmenId == ogretmen.Id)
                    .Select(x => x.Id)
                    .ToListAsync();

                model.SicilNo = ogretmen.SicilNo;
                model.Unvan = ogretmen.Unvan;
                model.Brans = ogretmen.Brans;
                model.Telefon = ogretmen.Telefon;
                model.Bolum = ogretmen.Bolum?.Ad;
                model.ProfilFotografUrl = ogretmen.ProfilFotografUrl;
                model.TcKimlikNo = ogretmen.TcKimlikNo;
                model.DogumTarihi = ogretmen.DogumTarihi;
                model.DogumYeri = ogretmen.DogumYeri;
                model.Cinsiyet = ogretmen.Cinsiyet;
                model.KanGrubu = ogretmen.KanGrubu;
                model.MedeniDurum = ogretmen.MedeniDurum;
                model.MezunUniversite = ogretmen.MezunUniversite;
                model.AdresIl = ogretmen.AdresIl;
                model.AdresIlce = ogretmen.AdresIlce;
                model.AdresSemt = ogretmen.AdresSemt;
                model.AdresMahalle = ogretmen.AdresMahalle;
                model.PostaKodu = ogretmen.PostaKodu;
                model.AcikAdres = ogretmen.AcikAdres;
                model.AdSoyad = ogretmen.TamAd;
                model.ToplamDers = acilimIds.Count;
                model.ToplamOgrenci = await _context.OgrenciDersler
                    .Where(x => acilimIds.Contains(x.DersAcilimiId))
                    .Select(x => x.OgrenciId)
                    .Distinct()
                    .CountAsync();
                model.ToplamYoklama = await _context.Devamsizliklar.CountAsync(x => acilimIds.Contains(x.DersAcilimiId));
            }
        }

        if (kullanici.Rol == UserRoles.Ogrenci && kullanici.BagliOgrenciId.HasValue)
        {
            var ogrenci = await _context.Ogrenciler
                .Include(x => x.Sube)
                .ThenInclude(x => x!.Bolum)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == kullanici.BagliOgrenciId.Value);

            if (ogrenci is not null)
            {
                model.Numara = ogrenci.Numara;
                model.Bolum = ogrenci.Sube?.Bolum.Ad ?? ogrenci.Bolum;
                model.Sinif = ogrenci.Sube?.SinifSeviyesi ?? ogrenci.Sinif;
                model.SubeKodu = ogrenci.Sube?.SubeKodu;
                model.ProfilFotografUrl = ogrenci.ProfilFotografUrl;
                model.TcKimlikNo = ogrenci.TcKimlikNo;
                model.DogumTarihi = ogrenci.DogumTarihi;
                model.DogumYeri = ogrenci.DogumYeri;
                model.Cinsiyet = ogrenci.Cinsiyet;
                model.KanGrubu = ogrenci.KanGrubu;
                model.MedeniDurum = ogrenci.MedeniDurum;
                model.AdresIl = ogrenci.AdresIl;
                model.AdresIlce = ogrenci.AdresIlce;
                model.AdresSemt = ogrenci.AdresSemt;
                model.AdresMahalle = ogrenci.AdresMahalle;
                model.PostaKodu = ogrenci.PostaKodu;
                model.AcikAdres = ogrenci.AcikAdres;
                model.AldigiDersSayisi = await _context.OgrenciDersler.CountAsync(x => x.OgrenciId == ogrenci.Id);
                model.GenelOrtalama = await _context.Notlar
                    .Where(x => x.OgrenciId == ogrenci.Id && x.DersAcilimi.NotlarYayinlandiMi)
                    .Select(x => (double?)x.Ortalama)
                    .AverageAsync() ?? 0;
                model.ToplamYoklama = await _context.Devamsizliklar.CountAsync(x => x.OgrenciId == ogrenci.Id);
                model.DevamsizlikSayisi = await _context.Devamsizliklar.CountAsync(x => x.OgrenciId == ogrenci.Id && !x.KatildiMi);
            }
        }

        return View(model);
    }
}
