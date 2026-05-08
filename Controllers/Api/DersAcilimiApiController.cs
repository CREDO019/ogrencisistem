using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.ApiDtos;

namespace OgrenciDersYonetim.Controllers.Api;

[Route("api/ders-acilimlari")]
public class DersAcilimiApiController : ApiBaseController
{
    private readonly AppDbContext _context;

    public DersAcilimiApiController(AppDbContext context)
    {
        _context = context;
    }

    // GET api/ders-acilimlari — Rol bazlı
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<DersAcilimiDto>>>> GetDersAcilimlari([FromQuery] bool? aktifMi)
    {
        var userId = GetUserId();
        if (!userId.HasValue) return Unauthorized(ApiResponse<List<DersAcilimiDto>>.Fail("Yetkisiz."));

        IQueryable<Models.Entities.DersAcilimi> query;

        if (IsAdmin() || IsProjectAdmin())
        {
            query = _context.DersAcilimlari
                .Include(x => x.Ders)
                .Include(x => x.Ogretmen)
                .Include(x => x.Sube).ThenInclude(x => x!.Bolum);

            if (!IsProjectAdmin())
            {
                query = query.Where(x => x.KullaniciId == userId.Value);
            }
        }
        else if (IsOgretmen())
        {
            var ogretmenId = GetBagliOgretmenId();
            if (!ogretmenId.HasValue) return Forbid();

            query = _context.DersAcilimlari
                .Include(x => x.Ders)
                .Include(x => x.Ogretmen)
                .Include(x => x.Sube).ThenInclude(x => x!.Bolum)
                .Where(x => x.OgretmenId == ogretmenId.Value);
        }
        else if (IsOgrenci())
        {
            var ogrenciId = GetBagliOgrenciId();
            if (!ogrenciId.HasValue) return Forbid();

            var kayitliIds = await _context.OgrenciDersler
                .Where(x => x.OgrenciId == ogrenciId.Value)
                .Select(x => x.DersAcilimiId).ToListAsync();

            query = _context.DersAcilimlari
                .Include(x => x.Ders)
                .Include(x => x.Ogretmen)
                .Include(x => x.Sube).ThenInclude(x => x!.Bolum)
                .Where(x => kayitliIds.Contains(x.Id));
        }
        else return Forbid();

        if (aktifMi.HasValue)
            query = query.Where(x => x.AktifMi == aktifMi.Value);

        var ogrenciSayilari = await _context.OgrenciDersler
            .GroupBy(x => x.DersAcilimiId)
            .Select(x => new { x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);

        var list = await query
            .OrderBy(x => x.Ders.DersKodu)
            .Select(x => new DersAcilimiDto
            {
                Id = x.Id,
                DersId = x.DersId,
                DersKodu = x.Ders.DersKodu,
                DersAdi = x.Ders.DersAdi,
                OgretmenId = x.OgretmenId,
                OgretmenAdiSoyadi = x.Ogretmen != null
                    ? x.Ogretmen.Ad + " " + x.Ogretmen.Soyad
                    : null,
                SubeId = x.SubeId,
                SubeBilgisi = x.Sube != null
                    ? x.Sube.Bolum.Ad + " / " + x.Sube.SinifSeviyesi + "-" + x.Sube.SubeKodu
                    : "-",
                AkademikYil = x.AkademikYil,
                Donem = x.Donem,
                AktifMi = x.AktifMi
            })
            .ToListAsync();

        foreach (var d in list)
            d.OgrenciSayisi = ogrenciSayilari.GetValueOrDefault(d.Id);

        return Ok(ApiResponse<List<DersAcilimiDto>>.Ok(list));
    }
}
