using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.ApiDtos;
using OgrenciDersYonetim.Models.Entities;

namespace OgrenciDersYonetim.Controllers.Api;

[Route("api/devamsizlik")]
public class DevamsizlikApiController : ApiBaseController
{
    private readonly AppDbContext _context;

    public DevamsizlikApiController(AppDbContext context)
    {
        _context = context;
    }

    // GET api/devamsizlik?dersAcilimiId=3
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<DevamsizlikDto>>>> GetDevamsizliklar([FromQuery] int? dersAcilimiId)
    {
        var scope = await GetScopeAsync();
        if (scope is null) return Unauthorized(ApiResponse<List<DevamsizlikDto>>.Fail("Yetkisiz."));

        var query = _context.Devamsizliklar
            .Include(x => x.Ogrenci)
            .Include(x => x.DersAcilimi).ThenInclude(x => x.Ders)
            .AsQueryable();

        if (!scope.IsProjectAdmin)
        {
            query = query.Where(x => x.KullaniciId == scope.TenantUserId);
        }

        if (scope.IsTeacher)
            query = query.Where(x => scope.AllowedOpenings.Contains(x.DersAcilimiId));

        if (dersAcilimiId.HasValue)
            query = query.Where(x => x.DersAcilimiId == dersAcilimiId.Value);

        var kayitlar = await query
            .OrderByDescending(x => x.Tarih)
            .ThenBy(x => x.Ogrenci.Ad)
            .Select(x => new DevamsizlikDto
            {
                Id = x.Id,
                OgrenciId = x.OgrenciId,
                OgrenciAdSoyad = x.Ogrenci.Ad + " " + x.Ogrenci.Soyad,
                OgrenciNumara = x.Ogrenci.Numara,
                DersAcilimiId = x.DersAcilimiId,
                DersKodu = x.DersAcilimi.Ders.DersKodu,
                Tarih = x.Tarih,
                KatildiMi = x.KatildiMi,
                Aciklama = x.Aciklama
            })
            .ToListAsync();

        return Ok(ApiResponse<List<DevamsizlikDto>>.Ok(kayitlar));
    }

    // POST api/devamsizlik (toplu yoklama kayıt)
    [HttpPost]
    public async Task<ActionResult<ApiResponse>> KaydetYoklama([FromBody] YoklamaKayitDto dto)
    {
        var scope = await GetScopeAsync();
        if (scope is null) return Unauthorized(ApiResponse.Fail("Yetkisiz."));

        if (scope.IsTeacher && !scope.AllowedOpenings.Contains(dto.DersAcilimiId))
            return StatusCode(403, ApiResponse.Fail("Bu derse erişim yetkiniz yok."));

        var effectiveTenantUserId = await ResolveTenantUserIdAsync(dto.DersAcilimiId, scope);
        if (!effectiveTenantUserId.HasValue)
            return BadRequest(ApiResponse.Fail("Geçersiz ders açılımı."));

        var tarih = dto.Tarih.Date;
        var ogrenciIds = dto.Ogrenciler.Select(x => x.OgrenciId).Distinct().ToList();

        var uygunOgrenciler = await _context.OgrenciDersler
            .Where(x => x.DersAcilimiId == dto.DersAcilimiId && ogrenciIds.Contains(x.OgrenciId))
            .Select(x => x.OgrenciId).ToListAsync();

        if (uygunOgrenciler.Count != ogrenciIds.Count)
            return BadRequest(ApiResponse.Fail("Derse ait olmayan öğrenciler tespit edildi."));

        var mevcutKayitlar = await _context.Devamsizliklar
            .Where(x =>
                x.KullaniciId == effectiveTenantUserId.Value &&
                x.DersAcilimiId == dto.DersAcilimiId &&
                ogrenciIds.Contains(x.OgrenciId) &&
                x.Tarih.Date == tarih)
            .ToListAsync();

        var aciklama = string.IsNullOrWhiteSpace(dto.Aciklama) ? null : dto.Aciklama.Trim();
        int eklenen = 0, guncellenen = 0;

        foreach (var item in dto.Ogrenciler)
        {
            var mevcut = mevcutKayitlar.FirstOrDefault(x => x.OgrenciId == item.OgrenciId);
            if (mevcut is null)
            {
                _context.Devamsizliklar.Add(new Devamsizlik
                {
                    OgrenciId = item.OgrenciId,
                    DersAcilimiId = dto.DersAcilimiId,
                    KullaniciId = effectiveTenantUserId.Value,
                    Tarih = tarih,
                    KatildiMi = item.KatildiMi,
                    Aciklama = aciklama
                });
                eklenen++;
            }
            else
            {
                mevcut.KatildiMi = item.KatildiMi;
                mevcut.Aciklama = aciklama;
                guncellenen++;
            }
        }

        await _context.SaveChangesAsync();
        return Ok(ApiResponse.Ok($"Yoklama kaydedildi. Yeni: {eklenen}, Güncellenen: {guncellenen}"));
    }

    // DELETE api/devamsizlik/5
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse>> Delete(int id)
    {
        var scope = await GetScopeAsync();
        if (scope is null) return Unauthorized(ApiResponse.Fail("Yetkisiz."));

        var query = _context.Devamsizliklar
            .Where(x => x.Id == id);
        if (!scope.IsProjectAdmin)
        {
            query = query.Where(x => x.KullaniciId == scope.TenantUserId);
        }
        if (scope.IsTeacher) query = query.Where(x => scope.AllowedOpenings.Contains(x.DersAcilimiId));

        var kayit = await query.FirstOrDefaultAsync();
        if (kayit is null) return NotFound(ApiResponse.Fail("Devamsızlık kaydı bulunamadı."));

        _context.Devamsizliklar.Remove(kayit);
        await _context.SaveChangesAsync();
        return Ok(ApiResponse.Ok("Devamsızlık kaydı silindi."));
    }

    // GET api/devamsizlik/ogrenciler/{dersAcilimiId}?tarih=2026-05-06
    // Yoklama formu için öğrenci listesi + mevcut yoklama durumunu döner
    [HttpGet("ogrenciler/{dersAcilimiId:int}")]
    public async Task<ActionResult<ApiResponse<List<YoklamaOgrenciDto>>>> GetOgrencilerForYoklama(
        int dersAcilimiId, [FromQuery] DateTime? tarih)
    {
        var scope = await GetScopeAsync();
        if (scope is null) return Unauthorized(ApiResponse<List<YoklamaOgrenciDto>>.Fail("Yetkisiz."));

        if (scope.IsTeacher && !scope.AllowedOpenings.Contains(dersAcilimiId))
            return StatusCode(403, ApiResponse<List<YoklamaOgrenciDto>>.Fail("Bu derse erişim yetkiniz yok."));

        var hedefTarih = (tarih ?? DateTime.Today).Date;
        var effectiveTenantUserId = await ResolveTenantUserIdAsync(dersAcilimiId, scope);
        if (!effectiveTenantUserId.HasValue)
            return BadRequest(ApiResponse<List<YoklamaOgrenciDto>>.Fail("Geçersiz ders açılımı."));

        var mevcutKayitlar = await _context.Devamsizliklar
            .Where(x => x.DersAcilimiId == dersAcilimiId &&
                        x.KullaniciId == effectiveTenantUserId.Value &&
                        x.Tarih.Date == hedefTarih)
            .ToDictionaryAsync(x => x.OgrenciId, x => x.KatildiMi);

        var ogrenciler = await _context.OgrenciDersler
            .Where(x => x.DersAcilimiId == dersAcilimiId)
            .Include(x => x.Ogrenci)
            .OrderBy(x => x.Ogrenci.Ad).ThenBy(x => x.Ogrenci.Soyad)
            .Select(x => new YoklamaOgrenciDto
            {
                OgrenciId = x.OgrenciId,
                KatildiMi = mevcutKayitlar.ContainsKey(x.OgrenciId) ? mevcutKayitlar[x.OgrenciId] : false
            })
            .ToListAsync();

        return Ok(ApiResponse<List<YoklamaOgrenciDto>>.Ok(ogrenciler));
    }

    private async Task<AccessScope?> GetScopeAsync()
    {
        var userId = GetUserId();
        if (!userId.HasValue) return null;
        if (IsAdmin() || IsProjectAdmin())
        {
            return new AccessScope { TenantUserId = userId.Value, IsProjectAdmin = IsProjectAdmin() };
        }

        var ogretmenId = GetBagliOgretmenId();
        if (!ogretmenId.HasValue) return null;
        var ogretmen = await _context.Ogretmenler.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == ogretmenId.Value);
        if (ogretmen is null) return null;

        return new AccessScope
        {
            TenantUserId = ogretmen.KullaniciId,
            IsTeacher = true,
            AllowedOpenings = await _context.DersAcilimlari
                .Where(x => x.OgretmenId == ogretmen.Id).Select(x => x.Id).ToListAsync()
        };
    }

    private sealed class AccessScope
    {
        public int TenantUserId { get; set; }
        public bool IsProjectAdmin { get; set; }
        public bool IsTeacher { get; set; }
        public List<int> AllowedOpenings { get; set; } = new();
    }

    private async Task<int?> ResolveTenantUserIdAsync(int dersAcilimiId, AccessScope scope)
    {
        if (!scope.IsProjectAdmin)
        {
            return scope.TenantUserId;
        }

        return await _context.DersAcilimlari
            .Where(x => x.Id == dersAcilimiId)
            .Select(x => (int?)x.KullaniciId)
            .FirstOrDefaultAsync();
    }
}
