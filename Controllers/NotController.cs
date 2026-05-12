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

[Authorize(Roles = UserRoles.Admin + "," + UserRoles.ProjeAdmin + "," + UserRoles.Ogretmen)]
[SessionAuthorize]
public class NotController : Controller
{
    private readonly AppDbContext _context;
    private readonly NotHesaplamaService _notHesaplamaService;

    public NotController(AppDbContext context, NotHesaplamaService notHesaplamaService)
    {
        _context = context;
        _notHesaplamaService = notHesaplamaService;
    }

    [HttpGet("/Not")]
    public IActionResult Root()
    {
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Index(
        int? dersAcilimiId,
        int? ogretmenId,
        string? durum,
        string? sistem,
        string? arama)
    {
        var scope = await GetAccessScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var baseQuery = ApplyNotScope(
            _context.DersAcilimlari.AsNoTracking()
                .Include(x => x.Ders)
                .Include(x => x.Ogretmen)
                .Include(x => x.Sube)
                .ThenInclude(x => x!.Bolum),
            scope);

        var filtered = baseQuery;

        if (dersAcilimiId.HasValue && dersAcilimiId.Value > 0)
        {
            filtered = filtered.Where(x => x.Id == dersAcilimiId.Value);
        }

        if (ogretmenId.HasValue && ogretmenId.Value > 0)
        {
            filtered = filtered.Where(x => x.OgretmenId == ogretmenId.Value);
        }

        if (string.Equals(sistem, "bagil", StringComparison.OrdinalIgnoreCase))
        {
            filtered = filtered.Where(x => x.BagilDegerlendirmeAktifMi);
        }
        else if (string.Equals(sistem, "mutlak", StringComparison.OrdinalIgnoreCase))
        {
            filtered = filtered.Where(x => !x.BagilDegerlendirmeAktifMi);
        }

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var term = arama.Trim();
            filtered = filtered.Where(x =>
                x.Ders.DersKodu.Contains(term)
                || x.Ders.DersAdi.Contains(term)
                || (x.Ogretmen != null &&
                    ((x.Ogretmen.Ad != null && x.Ogretmen.Ad.Contains(term)) ||
                     (x.Ogretmen.Soyad != null && x.Ogretmen.Soyad.Contains(term))))
                || (x.Sube != null &&
                    (x.Sube.SubeKodu.Contains(term)
                     || x.Sube.Bolum.Ad.Contains(term))));
        }

        var acilimlar = await filtered
            .OrderBy(x => x.Ders.DersKodu)
            .ThenBy(x => x.Sube!.Bolum.Ad)
            .ThenBy(x => x.Sube!.SinifSeviyesi)
            .ToListAsync();

        var acilimIds = acilimlar.Select(x => x.Id).ToList();

        var ogrenciSayilari = acilimIds.Count == 0
            ? new Dictionary<int, int>()
            : await _context.OgrenciDersler
                .Where(x => acilimIds.Contains(x.DersAcilimiId))
                .GroupBy(x => x.DersAcilimiId)
                .Select(x => new { x.Key, Count = x.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);

        var notSayilari = acilimIds.Count == 0
            ? new Dictionary<int, int>()
            : await _context.Notlar
                .Where(x => acilimIds.Contains(x.DersAcilimiId))
                .GroupBy(x => x.DersAcilimiId)
                .Select(x => new { x.Key, Count = x.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);

        var ozet = acilimlar.Select(x => new NotDersAcilimiOzetViewModel
        {
            DersAcilimiId = x.Id,
            DersKodu = x.Ders.DersKodu,
            DersAdi = x.Ders.DersAdi,
            SubeBilgisi = x.Sube != null ? x.Sube.Bolum.Ad + " / " + x.Sube.SinifSeviyesi + "-" + x.Sube.SubeKodu : "-",
            AkademikBilgi = x.AkademikYil + " / " + x.Donem,
            OgretmenAdiSoyadi = x.Ogretmen?.TamAd,
            EctsKredisi = x.Ders.EctsKredisi,
            OgrenciSayisi = ogrenciSayilari.GetValueOrDefault(x.Id),
            NotGirilenOgrenciSayisi = notSayilari.GetValueOrDefault(x.Id),
            BagilDegerlendirmeAktifMi = x.BagilDegerlendirmeAktifMi,
            NotlarYayinlandiMi = x.NotlarYayinlandiMi,
            SinifOrtalamasi = x.SinifOrtalamasi,
            StandartSapma = x.StandartSapma,
            NotlarYayinlanmaTarihi = x.NotlarYayinlanmaTarihi
        }).AsEnumerable();

        if (string.Equals(durum, "yayinlandi", StringComparison.OrdinalIgnoreCase))
        {
            ozet = ozet.Where(x => x.NotlarYayinlandiMi);
        }
        else if (string.Equals(durum, "taslak", StringComparison.OrdinalIgnoreCase))
        {
            ozet = ozet.Where(x => !x.NotlarYayinlandiMi);
        }
        else if (string.Equals(durum, "eksik", StringComparison.OrdinalIgnoreCase))
        {
            ozet = ozet.Where(x => x.OgrenciSayisi > 0 && x.NotGirilenOgrenciSayisi < x.OgrenciSayisi);
        }

        var kayitlar = ozet.ToList();

        var dersListe = await baseQuery
            .OrderBy(x => x.Ders.DersKodu)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Ders.DersKodu + " - " + x.Ders.DersAdi + " / " +
                       (x.Sube != null ? x.Sube.Bolum.Ad + " " + x.Sube.SinifSeviyesi + "-" + x.Sube.SubeKodu : "-"),
                Selected = dersAcilimiId.HasValue && dersAcilimiId.Value == x.Id
            })
            .ToListAsync();

        var ogretmenIdleri = await baseQuery.Where(x => x.OgretmenId != null)
            .Select(x => x.OgretmenId!.Value)
            .Distinct()
            .ToListAsync();

        var ogretmenler = await _context.Ogretmenler
            .Where(x => ogretmenIdleri.Contains(x.Id))
            .OrderBy(x => x.Ad)
            .ThenBy(x => x.Soyad)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Ad + " " + x.Soyad,
                Selected = ogretmenId.HasValue && ogretmenId.Value == x.Id
            })
            .ToListAsync();

        var model = new NotIndexViewModel
        {
            DersAcilimiId = dersAcilimiId,
            OgretmenId = ogretmenId,
            Durum = durum,
            Sistem = sistem,
            Arama = arama,
            DersAcilimiListesi = dersListe,
            OgretmenListesi = ogretmenler,
            DurumListesi = BuildNotDurumSelectItems(durum),
            SistemListesi = BuildNotSistemSelectItems(sistem),
            Kayitlar = kayitlar
        };

        return View(model);
    }

    private static IQueryable<DersAcilimi> ApplyNotScope(IQueryable<DersAcilimi> query, AccessScope scope)
    {
        if (!scope.IsProjectAdmin)
        {
            query = query.Where(x => x.KullaniciId == scope.TenantUserId);
        }

        if (scope.IsTeacher)
        {
            query = query.Where(x => scope.AllowedOpenings.Contains(x.Id));
        }

        return query;
    }

    private static List<SelectListItem> BuildNotDurumSelectItems(string? secili)
    {
        secili ??= "";
        bool S(string value) =>
            string.Equals(secili.Trim(), value, StringComparison.OrdinalIgnoreCase);

        return
        [
            new SelectListItem { Value = "", Text = "Tum durumlar", Selected = string.IsNullOrWhiteSpace(secili) },
            new SelectListItem { Value = "yayinlandi", Text = "Yayinlandi", Selected = S("yayinlandi") },
            new SelectListItem { Value = "taslak", Text = "Taslak", Selected = S("taslak") },
            new SelectListItem { Value = "eksik", Text = "Eksik girisler", Selected = S("eksik") }
        ];
    }

    private static List<SelectListItem> BuildNotSistemSelectItems(string? secili)
    {
        secili ??= "";
        bool S(string value) =>
            string.Equals(secili.Trim(), value, StringComparison.OrdinalIgnoreCase);

        return
        [
            new SelectListItem { Value = "", Text = "Tum sistemler", Selected = string.IsNullOrWhiteSpace(secili) },
            new SelectListItem { Value = "bagil", Text = "Bagil", Selected = S("bagil") },
            new SelectListItem { Value = "mutlak", Text = "Mutlak", Selected = S("mutlak") }
        ];
    }

    [HttpGet]
    public async Task<IActionResult> Entry(int dersAcilimiId)
    {
        var scope = await GetAccessScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        var model = await BuildEntryModelAsync(dersAcilimiId, scope);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveDraft(NotTopluGirisViewModel model)
    {
        var scope = await GetAccessScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!scope.IsTeacher)
        {
            TempData["ErrorMessage"] = "Not taslağı yalnızca öğretmen tarafından kaydedilebilir.";
            return RedirectToAction(nameof(Entry), new { dersAcilimiId = model.DersAcilimiId });
        }

        var dersAcilimi = await LoadDersAcilimiAsync(model.DersAcilimiId, scope);
        if (dersAcilimi is null)
        {
            return NotFound();
        }

        PopulateEntryMeta(model, dersAcilimi, saltOkunur: false);

        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Lütfen girilen notları kontrol ediniz.";
            return View("Entry", model);
        }

        var ogrenciIdleri = await _context.OgrenciDersler
            .Where(x => x.DersAcilimiId == model.DersAcilimiId)
            .Select(x => x.OgrenciId)
            .ToListAsync();

        var hataVar = false;

        foreach (var satir in model.OgrenciNotlari.Where(x => ogrenciIdleri.Contains(x.OgrenciId)))
        {
            if (satir.Vize is null && satir.Final is null)
            {
                continue;
            }

            if (satir.Vize is null || satir.Final is null)
            {
                ModelState.AddModelError(string.Empty, satir.OgrenciAdiSoyadi + " için vize ve final birlikte girilmelidir.");
                hataVar = true;
                continue;
            }

            if (satir.Vize < 0 || satir.Vize > 100 || satir.Final < 0 || satir.Final > 100)
            {
                ModelState.AddModelError(string.Empty, satir.OgrenciAdiSoyadi + " için notlar 0 ile 100 arasında olmalıdır.");
                hataVar = true;
            }
        }

        if (hataVar)
        {
            TempData["ErrorMessage"] = "Lütfen girilen notları kontrol ediniz.";
            return View("Entry", model);
        }

        var mevcutNotlar = dersAcilimi.Notlar.ToDictionary(x => x.OgrenciId);
        var simdi = DateTime.Now;

        foreach (var satir in model.OgrenciNotlari.Where(x => ogrenciIdleri.Contains(x.OgrenciId)))
        {
            var vizeBos = satir.Vize is null;
            var finalBos = satir.Final is null;
            mevcutNotlar.TryGetValue(satir.OgrenciId, out var mevcutNot);

            if (vizeBos && finalBos)
            {
                if (mevcutNot is not null)
                {
                    dersAcilimi.Notlar.Remove(mevcutNot);
                    _context.Notlar.Remove(mevcutNot);
                }

                continue;
            }

            if (mevcutNot is null)
            {
                mevcutNot = new Not
                {
                    OgrenciId = satir.OgrenciId,
                    DersAcilimiId = dersAcilimi.Id,
                    KullaniciId = scope.TenantUserId,
                    UniversiteId = dersAcilimi.UniversiteId,
                    OlusturmaTarihi = simdi
                };

                dersAcilimi.Notlar.Add(mevcutNot);
                mevcutNotlar[satir.OgrenciId] = mevcutNot;
            }
            else
            {
                mevcutNot.GuncellenmeTarihi = simdi;
            }

            mevcutNot.Vize = satir.Vize ?? 0;
            mevcutNot.Final = satir.Final ?? 0;
            mevcutNot.Aciklama = string.IsNullOrWhiteSpace(satir.Aciklama) ? null : satir.Aciklama.Trim();
            mevcutNot.UniversiteId = dersAcilimi.UniversiteId;
        }

        var guncelNotlar = dersAcilimi.Notlar.ToList();
        _notHesaplamaService.DersAcilimiNotlariniHesapla(dersAcilimi, guncelNotlar);

        dersAcilimi.NotlarYayinlandiMi = false;
        dersAcilimi.NotlarYayinlanmaTarihi = null;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Not taslağı kaydedildi. Öğrenciler bu notları henüz göremez.";
        return RedirectToAction(nameof(Entry), new { dersAcilimiId = dersAcilimi.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Publish(int dersAcilimiId)
    {
        var scope = await GetAccessScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!scope.IsTeacher)
        {
            TempData["ErrorMessage"] = "Notları yalnızca öğretmen yayınlayabilir.";
            return RedirectToAction(nameof(Index));
        }

        var dersAcilimi = await LoadDersAcilimiAsync(dersAcilimiId, scope);
        if (dersAcilimi is null)
        {
            return NotFound();
        }

        var ogrenciSayisi = await _context.OgrenciDersler
            .CountAsync(x => x.DersAcilimiId == dersAcilimi.Id);

        if (ogrenciSayisi == 0)
        {
            TempData["ErrorMessage"] = "Bu ders açılımında kayıtlı öğrenci yok.";
            return RedirectToAction(nameof(Entry), new { dersAcilimiId });
        }

        if (dersAcilimi.Notlar.Count != ogrenciSayisi)
        {
            TempData["ErrorMessage"] = "Tüm öğrencilere not girilmeden yayınlama yapılamaz.";
            return RedirectToAction(nameof(Entry), new { dersAcilimiId });
        }

        _notHesaplamaService.DersAcilimiNotlariniHesapla(dersAcilimi, dersAcilimi.Notlar.ToList());
        dersAcilimi.NotlarYayinlandiMi = true;
        dersAcilimi.NotlarYayinlanmaTarihi = DateTime.Now;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Notlar yayınlandı. Öğrenciler artık görebilir.";
        return RedirectToAction(nameof(Entry), new { dersAcilimiId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unpublish(int dersAcilimiId)
    {
        var scope = await GetAccessScopeAsync();
        if (scope is null)
        {
            return RedirectToAction("Login", "Account");
        }

        if (!scope.IsTeacher)
        {
            TempData["ErrorMessage"] = "Notları yalnızca öğretmen yayından kaldırabilir.";
            return RedirectToAction(nameof(Index));
        }

        var dersAcilimi = await LoadDersAcilimiAsync(dersAcilimiId, scope);
        if (dersAcilimi is null)
        {
            return NotFound();
        }

        dersAcilimi.NotlarYayinlandiMi = false;
        dersAcilimi.NotlarYayinlanmaTarihi = null;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Notlar yayından kaldırıldı.";
        return RedirectToAction(nameof(Entry), new { dersAcilimiId });
    }

    private async Task<AccessScope?> GetAccessScopeAsync()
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

    private async Task<DersAcilimi?> LoadDersAcilimiAsync(int dersAcilimiId, AccessScope scope)
    {
        var query = _context.DersAcilimlari
            .Include(x => x.Ders)
            .Include(x => x.Ogretmen)
            .Include(x => x.Sube)
            .ThenInclude(x => x!.Bolum)
            .Include(x => x.Notlar)
            .Where(x => x.Id == dersAcilimiId);

        if (!scope.IsProjectAdmin)
        {
            query = query.Where(x => x.KullaniciId == scope.TenantUserId);
        }

        if (scope.IsTeacher)
        {
            query = query.Where(x => scope.AllowedOpenings.Contains(x.Id));
        }

        return await query.FirstOrDefaultAsync();
    }

    private async Task<NotTopluGirisViewModel?> BuildEntryModelAsync(int dersAcilimiId, AccessScope scope)
    {
        var dersAcilimi = await LoadDersAcilimiAsync(dersAcilimiId, scope);
        if (dersAcilimi is null)
        {
            return null;
        }

        _notHesaplamaService.DersAcilimiNotlariniHesapla(dersAcilimi, dersAcilimi.Notlar.ToList());

        var ogrenciler = await _context.OgrenciDersler
            .Where(x => x.DersAcilimiId == dersAcilimi.Id)
            .Include(x => x.Ogrenci)
            .OrderBy(x => x.Ogrenci.Ad)
            .ThenBy(x => x.Ogrenci.Soyad)
            .Select(x => new
            {
                x.OgrenciId,
                x.Ogrenci.Ad,
                x.Ogrenci.Soyad,
                x.Ogrenci.Numara
            })
            .ToListAsync();

        var notMap = dersAcilimi.Notlar.ToDictionary(x => x.OgrenciId);

        var model = new NotTopluGirisViewModel
        {
            SaltOkunur = !scope.IsTeacher
        };

        PopulateEntryMeta(model, dersAcilimi, model.SaltOkunur);
        model.OgrenciNotlari = ogrenciler.Select(x =>
        {
            notMap.TryGetValue(x.OgrenciId, out var not);
            return new NotSatirViewModel
            {
                OgrenciId = x.OgrenciId,
                OgrenciAdiSoyadi = x.Ad + " " + x.Soyad,
                Numara = x.Numara,
                Vize = not?.Vize,
                Final = not?.Final,
                Aciklama = not?.Aciklama,
                HamBasariNotu = not?.HamBasariNotu,
                TNotu = not?.TNotu,
                HarfNotu = not?.HarfNotu,
                GectiMi = not?.GectiMi
            };
        }).ToList();

        return model;
    }

    private static void PopulateEntryMeta(NotTopluGirisViewModel model, DersAcilimi dersAcilimi, bool saltOkunur)
    {
        model.DersAcilimiId = dersAcilimi.Id;
        model.DersBilgisi = dersAcilimi.Ders.DersKodu + " - " + dersAcilimi.Ders.DersAdi;
        model.SubeBilgisi = dersAcilimi.Sube != null
            ? dersAcilimi.Sube.Bolum.Ad + " / " + dersAcilimi.Sube.SinifSeviyesi + "-" + dersAcilimi.Sube.SubeKodu
            : "-";
        model.OgretmenAdiSoyadi = dersAcilimi.Ogretmen?.TamAd;
        model.AkademikYil = dersAcilimi.AkademikYil;
        model.Donem = dersAcilimi.Donem;
        model.EctsKredisi = dersAcilimi.Ders.EctsKredisi;
        model.VizeAgirlikYuzdesi = dersAcilimi.VizeAgirlikYuzdesi;
        model.FinalAgirlikYuzdesi = dersAcilimi.FinalAgirlikYuzdesi;
        model.BagilDegerlendirmeAktifMi = dersAcilimi.BagilDegerlendirmeAktifMi;
        model.NotlarYayinlandiMi = dersAcilimi.NotlarYayinlandiMi;
        model.NotlarYayinlanmaTarihi = dersAcilimi.NotlarYayinlanmaTarihi;
        model.SinifOrtalamasi = dersAcilimi.SinifOrtalamasi;
        model.StandartSapma = dersAcilimi.StandartSapma;
        model.SaltOkunur = saltOkunur;
    }

    private sealed class AccessScope
    {
        public int TenantUserId { get; set; }
        public bool IsProjectAdmin { get; set; }
        public bool IsTeacher { get; set; }
        public List<int> AllowedOpenings { get; set; } = new();
    }
}
