using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.ApiDtos;
using OgrenciDersYonetim.Services;

namespace OgrenciDersYonetim.Controllers.Api;

[Route("api/notlar")]
public class NotApiController : ApiBaseController
{
    private readonly AppDbContext _context;
    private readonly NotHesaplamaService _notHesaplamaService;

    public NotApiController(AppDbContext context, NotHesaplamaService notHesaplamaService)
    {
        _context = context;
        _notHesaplamaService = notHesaplamaService;
    }

    // GET api/notlar?dersAcilimiId=5
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<NotDto>>>> GetNotlar([FromQuery] int? dersAcilimiId)
    {
        var scope = await GetScopeAsync();
        if (scope is null) return Unauthorized(ApiResponse<List<NotDto>>.Fail("Yetkisiz."));

        var query = _context.Notlar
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

        var notlar = await query
            .OrderBy(x => x.Ogrenci.Ad).ThenBy(x => x.Ogrenci.Soyad)
            .Select(x => new NotDto
            {
                Id = x.Id,
                OgrenciId = x.OgrenciId,
                OgrenciAdSoyad = x.Ogrenci.Ad + " " + x.Ogrenci.Soyad,
                OgrenciNumara = x.Ogrenci.Numara,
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

        return Ok(ApiResponse<List<NotDto>>.Ok(notlar));
    }

    // POST api/notlar
    [HttpPost]
    public async Task<ActionResult<ApiResponse<NotDto>>> CreateNot([FromBody] NotCreateDto dto)
    {
        var scope = await GetScopeAsync();
        if (scope is null) return Unauthorized(ApiResponse<NotDto>.Fail("Yetkisiz."));
        if (!scope.IsTeacher)
            return StatusCode(403, ApiResponse<NotDto>.Fail("Notlar yalnızca öğretmenler tarafından girilebilir."));

        if (!await IsValidSelectionAsync(dto.OgrenciId, dto.DersAcilimiId, scope))
            return BadRequest(ApiResponse<NotDto>.Fail("Geçersiz öğrenci veya ders açılımı."));

        if (await _context.Notlar.AnyAsync(x =>
                x.KullaniciId == scope.TenantUserId &&
                x.OgrenciId == dto.OgrenciId &&
                x.DersAcilimiId == dto.DersAcilimiId))
            return Conflict(ApiResponse<NotDto>.Fail("Bu öğrenci için not zaten kayıtlı."));

        var ortalama = _notHesaplamaService.OrtalamaHesapla(dto.Vize, dto.Final);
        var not = new Models.Entities.Not
        {
            OgrenciId = dto.OgrenciId,
            DersAcilimiId = dto.DersAcilimiId,
            KullaniciId = scope.TenantUserId,
            Vize = dto.Vize,
            Final = dto.Final,
            Ortalama = ortalama,
            HarfNotu = _notHesaplamaService.HarfNotuHesapla(ortalama),
            GectiMi = _notHesaplamaService.GectiMiHesapla(ortalama),
            Aciklama = string.IsNullOrWhiteSpace(dto.Aciklama) ? null : dto.Aciklama.Trim(),
            OlusturmaTarihi = DateTime.Now
        };

        _context.Notlar.Add(not);
        await _context.SaveChangesAsync();

        var ogrenci = await _context.Ogrenciler.FindAsync(dto.OgrenciId);
        var acilim = await _context.DersAcilimlari
            .Include(x => x.Ders).FirstOrDefaultAsync(x => x.Id == dto.DersAcilimiId);

        return CreatedAtAction(nameof(GetNotlar), new { dersAcilimiId = dto.DersAcilimiId },
            ApiResponse<NotDto>.Ok(new NotDto
            {
                Id = not.Id,
                OgrenciId = not.OgrenciId,
                OgrenciAdSoyad = ogrenci != null ? ogrenci.Ad + " " + ogrenci.Soyad : "",
                OgrenciNumara = ogrenci?.Numara ?? "",
                DersAcilimiId = not.DersAcilimiId,
                DersKodu = acilim?.Ders.DersKodu ?? "",
                DersAdi = acilim?.Ders.DersAdi ?? "",
                Vize = not.Vize,
                Final = not.Final,
                Ortalama = not.Ortalama,
                HarfNotu = not.HarfNotu,
                GectiMi = not.GectiMi,
                Aciklama = not.Aciklama,
                Tarih = not.OlusturmaTarihi
            }, "Not eklendi."));
    }

    // PUT api/notlar/5
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse>> UpdateNot(int id, [FromBody] NotCreateDto dto)
    {
        var scope = await GetScopeAsync();
        if (scope is null) return Unauthorized(ApiResponse.Fail("Yetkisiz."));
        if (!scope.IsTeacher)
            return StatusCode(403, ApiResponse.Fail("Notlar yalnızca öğretmenler tarafından düzenlenebilir."));

        var query = _context.Notlar.Where(x => x.Id == id && x.KullaniciId == scope.TenantUserId);
        if (scope.IsTeacher) query = query.Where(x => scope.AllowedOpenings.Contains(x.DersAcilimiId));

        var not = await query.FirstOrDefaultAsync();
        if (not is null) return NotFound(ApiResponse.Fail("Not bulunamadı."));

        var ortalama = _notHesaplamaService.OrtalamaHesapla(dto.Vize, dto.Final);
        not.Vize = dto.Vize;
        not.Final = dto.Final;
        not.Ortalama = ortalama;
        not.HarfNotu = _notHesaplamaService.HarfNotuHesapla(ortalama);
        not.GectiMi = _notHesaplamaService.GectiMiHesapla(ortalama);
        not.Aciklama = string.IsNullOrWhiteSpace(dto.Aciklama) ? null : dto.Aciklama.Trim();
        not.GuncellenmeTarihi = DateTime.Now;

        await _context.SaveChangesAsync();
        return Ok(ApiResponse.Ok("Not güncellendi."));
    }

    // DELETE api/notlar/5
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse>> DeleteNot(int id)
    {
        var scope = await GetScopeAsync();
        if (scope is null) return Unauthorized(ApiResponse.Fail("Yetkisiz."));
        if (!scope.IsTeacher)
            return StatusCode(403, ApiResponse.Fail("Notlar yalnızca öğretmenler tarafından silinebilir."));

        var query = _context.Notlar.Where(x => x.Id == id && x.KullaniciId == scope.TenantUserId);
        if (scope.IsTeacher) query = query.Where(x => scope.AllowedOpenings.Contains(x.DersAcilimiId));

        var not = await query.FirstOrDefaultAsync();
        if (not is null) return NotFound(ApiResponse.Fail("Not bulunamadı."));

        _context.Notlar.Remove(not);
        await _context.SaveChangesAsync();
        return Ok(ApiResponse.Ok("Not silindi."));
    }

    private async Task<AccessScope?> GetScopeAsync()
    {
        var userId = GetUserId();
        if (!userId.HasValue) return null;

        if (IsAdmin() || IsProjectAdmin())
        {
            return new AccessScope
            {
                TenantUserId = userId.Value,
                IsProjectAdmin = IsProjectAdmin()
            };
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
                .Where(x => x.OgretmenId == ogretmen.Id)
                .Select(x => x.Id).ToListAsync()
        };
    }

    private async Task<bool> IsValidSelectionAsync(int ogrenciId, int dersAcilimiId, AccessScope scope)
    {
        if (scope.IsTeacher && !scope.AllowedOpenings.Contains(dersAcilimiId)) return false;
        var acilimQuery = _context.DersAcilimlari.AsNoTracking().Where(x => x.Id == dersAcilimiId);
        if (!scope.IsProjectAdmin)
        {
            acilimQuery = acilimQuery.Where(x => x.KullaniciId == scope.TenantUserId);
        }

        var acilim = await acilimQuery.FirstOrDefaultAsync();
        if (acilim is null) return false;
        return await _context.OgrenciDersler.AnyAsync(x => x.OgrenciId == ogrenciId && x.DersAcilimiId == dersAcilimiId);
    }

    private sealed class AccessScope
    {
        public int TenantUserId { get; set; }
        public bool IsProjectAdmin { get; set; }
        public bool IsTeacher { get; set; }
        public List<int> AllowedOpenings { get; set; } = new();
    }
}
