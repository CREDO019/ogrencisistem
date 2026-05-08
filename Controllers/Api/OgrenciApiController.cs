using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.ApiDtos;

namespace OgrenciDersYonetim.Controllers.Api;

[Route("api/ogrenciler")]
public class OgrenciApiController : ApiBaseController
{
    private readonly AppDbContext _context;

    public OgrenciApiController(AppDbContext context)
    {
        _context = context;
    }

    // GET api/ogrenciler?isim=ali&numara=001&subeId=2
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<OgrenciListDto>>>> GetOgrenciler(
        [FromQuery] string? isim,
        [FromQuery] string? numara,
        [FromQuery] int? subeId)
    {
        var userId = GetUserId();
        if (!userId.HasValue || !HasAdminPanelAccess())
            return StatusCode(403, ApiResponse<List<OgrenciListDto>>.Fail("Yalnızca admin erişebilir."));

        var isProjectAdmin = IsProjectAdmin();

        var query = _context.Ogrenciler
            .Include(x => x.Sube).ThenInclude(x => x!.Bolum)
            .AsQueryable();

        if (!isProjectAdmin)
        {
            query = query.Where(x => x.KullaniciId == userId.Value);
        }

        if (!string.IsNullOrWhiteSpace(isim))
        {
            var f = isim.Trim();
            query = query.Where(x =>
                x.Ad.Contains(f) || x.Soyad.Contains(f) || (x.Ad + " " + x.Soyad).Contains(f));
        }

        if (!string.IsNullOrWhiteSpace(numara))
            query = query.Where(x => x.Numara.Contains(numara.Trim()));

        if (subeId.HasValue && subeId.Value > 0)
            query = query.Where(x => x.SubeId == subeId.Value);

        var list = await query
            .OrderBy(x => x.Ad).ThenBy(x => x.Soyad)
            .Select(x => new OgrenciListDto
            {
                Id = x.Id,
                Ad = x.Ad,
                Soyad = x.Soyad,
                Numara = x.Numara,
                Bolum = x.Sube != null ? x.Sube.Bolum.Ad : x.Bolum,
                Sinif = x.Sube != null ? x.Sube.SinifSeviyesi : x.Sinif,
                SubeAdi = x.Sube != null ? x.Sube.Bolum.Ad + " " + x.Sube.SinifSeviyesi + "-" + x.Sube.SubeKodu : null,
                ProfilFotografUrl = x.ProfilFotografUrl
            })
            .ToListAsync();

        return Ok(ApiResponse<List<OgrenciListDto>>.Ok(list));
    }

    // GET api/ogrenciler/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<OgrenciDetayDto>>> GetOgrenci(int id)
    {
        var userId = GetUserId();
        if (!userId.HasValue || !HasAdminPanelAccess())
            return StatusCode(403, ApiResponse<OgrenciDetayDto>.Fail("Yalnızca admin erişebilir."));

        var isProjectAdmin = IsProjectAdmin();

        var ogrenci = await _context.Ogrenciler
            .Include(x => x.Sube).ThenInclude(x => x!.Bolum)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && (isProjectAdmin || x.KullaniciId == userId.Value));

        if (ogrenci is null)
            return NotFound(ApiResponse<OgrenciDetayDto>.Fail("Öğrenci bulunamadı."));

        var notQuery = _context.Notlar
            .Include(x => x.DersAcilimi).ThenInclude(x => x.Ders)
            .Where(x => x.OgrenciId == id);

        if (!isProjectAdmin)
        {
            notQuery = notQuery.Where(x => x.KullaniciId == userId.Value);
        }

        var notlar = await notQuery.OrderBy(x => x.DersAcilimi.Ders.DersKodu)
            .Select(x => new NotDto
            {
                Id = x.Id,
                OgrenciId = x.OgrenciId,
                OgrenciAdSoyad = ogrenci.Ad + " " + ogrenci.Soyad,
                OgrenciNumara = ogrenci.Numara,
                DersAcilimiId = x.DersAcilimiId,
                DersKodu = x.DersAcilimi.Ders.DersKodu,
                DersAdi = x.DersAcilimi.Ders.DersAdi,
                Vize = x.Vize,
                Final = x.Final,
                Ortalama = x.Ortalama,
                HarfNotu = x.HarfNotu,
                GectiMi = x.GectiMi,
                Aciklama = x.Aciklama,
                Tarih = x.GuncellenmeTarihi ?? x.OlusturmaTarihi
            })
            .ToListAsync();

        var dto = new OgrenciDetayDto
        {
            Id = ogrenci.Id,
            Ad = ogrenci.Ad,
            Soyad = ogrenci.Soyad,
            Numara = ogrenci.Numara,
            Bolum = ogrenci.Sube?.Bolum.Ad ?? ogrenci.Bolum,
            Sinif = ogrenci.Sube?.SinifSeviyesi ?? ogrenci.Sinif,
            SubeAdi = ogrenci.Sube != null
                ? ogrenci.Sube.Bolum.Ad + " " + ogrenci.Sube.SinifSeviyesi + "-" + ogrenci.Sube.SubeKodu
                : null,
            ProfilFotografUrl = ogrenci.ProfilFotografUrl,
            TcKimlikNo = ogrenci.TcKimlikNo,
            DogumTarihi = ogrenci.DogumTarihi,
            DogumYeri = ogrenci.DogumYeri,
            Cinsiyet = ogrenci.Cinsiyet,
            KanGrubu = ogrenci.KanGrubu,
            MedeniDurum = ogrenci.MedeniDurum,
            AdresIl = ogrenci.AdresIl,
            AdresIlce = ogrenci.AdresIlce,
            AcikAdres = ogrenci.AcikAdres,
            Notlar = notlar
        };

        return Ok(ApiResponse<OgrenciDetayDto>.Ok(dto));
    }
}
