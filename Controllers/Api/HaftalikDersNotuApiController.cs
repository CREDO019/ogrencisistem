using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.ApiDtos;

namespace OgrenciDersYonetim.Controllers.Api;

[Route("api/haftalik-ders-notu")]
public class HaftalikDersNotuApiController : ApiBaseController
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public HaftalikDersNotuApiController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // GET api/haftalik-ders-notu?dersAcilimiId=3
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<HaftalikDersNotuDto>>>> GetNotlar([FromQuery] int? dersAcilimiId)
    {
        var baseUrl = $"{Request.Scheme}://{Request.Host}";

        if (IsOgrenci())
        {
            var ogrenciId = GetBagliOgrenciId();
            if (!ogrenciId.HasValue) return Forbid();

            var allowedOpenings = await _context.OgrenciDersler
                .Where(x => x.OgrenciId == ogrenciId.Value)
                .Select(x => x.DersAcilimiId).ToListAsync();

            var query = _context.HaftalikDersNotlari
                .Include(x => x.DersAcilimi).ThenInclude(x => x.Ders)
                .Include(x => x.DersAcilimi).ThenInclude(x => x.Sube).ThenInclude(x => x!.Bolum)
                .Where(x => allowedOpenings.Contains(x.DersAcilimiId));

            if (dersAcilimiId.HasValue && dersAcilimiId.Value > 0)
                query = query.Where(x => x.DersAcilimiId == dersAcilimiId.Value);

            var list = await query.OrderBy(x => x.DersAcilimi.Ders.DersKodu).ThenBy(x => x.HaftaNo)
                .Select(x => ToDto(x, baseUrl)).ToListAsync();

            return Ok(ApiResponse<List<HaftalikDersNotuDto>>.Ok(list));
        }

        // Admin & Ogretmen
        var scope = await GetManageScopeAsync();
        if (scope is null) return Unauthorized(ApiResponse<List<HaftalikDersNotuDto>>.Fail("Yetkisiz."));

        var manageQuery = _context.HaftalikDersNotlari
            .Include(x => x.DersAcilimi).ThenInclude(x => x.Ders)
            .Include(x => x.DersAcilimi).ThenInclude(x => x.Sube).ThenInclude(x => x!.Bolum)
            .AsQueryable();

        if (!scope.IsProjectAdmin)
        {
            manageQuery = manageQuery.Where(x => x.KullaniciId == scope.TenantUserId);
        }

        if (scope.IsTeacher)
            manageQuery = manageQuery.Where(x => scope.AllowedOpenings.Contains(x.DersAcilimiId));

        if (dersAcilimiId.HasValue && dersAcilimiId.Value > 0)
            manageQuery = manageQuery.Where(x => x.DersAcilimiId == dersAcilimiId.Value);

        var manageList = await manageQuery
            .OrderBy(x => x.DersAcilimi.Ders.DersKodu).ThenBy(x => x.HaftaNo)
            .Select(x => ToDto(x, baseUrl)).ToListAsync();

        return Ok(ApiResponse<List<HaftalikDersNotuDto>>.Ok(manageList));
    }

    private static HaftalikDersNotuDto ToDto(Models.Entities.HaftalikDersNotu x, string baseUrl)
        => new()
        {
            Id = x.Id,
            DersAcilimiId = x.DersAcilimiId,
            DersKodu = x.DersAcilimi.Ders.DersKodu,
            DersAdi = x.DersAcilimi.Ders.DersAdi,
            SubeBilgisi = x.DersAcilimi.Sube != null
                ? x.DersAcilimi.Sube.Bolum.Ad + " / " + x.DersAcilimi.Sube.SinifSeviyesi + "-" + x.DersAcilimi.Sube.SubeKodu
                : "-",
            HaftaNo = x.HaftaNo,
            Konu = x.Konu,
            Aciklama = x.Aciklama,
            DosyaAdi = x.DosyaAdi,
            DosyaUrl = $"{baseUrl}/{x.DosyaYolu.TrimStart('/')}",
            Tarih = x.GuncellenmeTarihi ?? x.OlusturmaTarihi
        };

    private async Task<ManageScope?> GetManageScopeAsync()
    {
        var userId = GetUserId();
        if (!userId.HasValue) return null;
        if (IsAdmin() || IsProjectAdmin())
        {
            return new ManageScope { TenantUserId = userId.Value, IsProjectAdmin = IsProjectAdmin() };
        }

        var ogretmenId = GetBagliOgretmenId();
        if (!ogretmenId.HasValue) return null;

        var ogretmen = await _context.Ogretmenler.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == ogretmenId.Value);
        if (ogretmen is null) return null;

        return new ManageScope
        {
            TenantUserId = ogretmen.KullaniciId,
            IsTeacher = true,
            AllowedOpenings = await _context.DersAcilimlari
                .Where(x => x.OgretmenId == ogretmen.Id).Select(x => x.Id).ToListAsync()
        };
    }

    private sealed class ManageScope
    {
        public int TenantUserId { get; set; }
        public bool IsProjectAdmin { get; set; }
        public bool IsTeacher { get; set; }
        public List<int> AllowedOpenings { get; set; } = new();
    }
}
