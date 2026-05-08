using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.Entities;

namespace OgrenciDersYonetim.Services;

public class JwtTokenService
{
    private readonly IConfiguration _configuration;
    private readonly AppDbContext _context;

    public JwtTokenService(IConfiguration configuration, AppDbContext context)
    {
        _configuration = configuration;
        _context = context;
    }

    public string GenerateAccessToken(Kullanici kullanici)
    {
        var secret = _configuration["Jwt:Secret"]
            ?? throw new InvalidOperationException("Jwt:Secret yapılandırılmamış.");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, kullanici.Id.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, kullanici.UserName),
            new(ClaimTypes.Name, kullanici.UserName),
            new(ClaimTypes.GivenName, kullanici.AdSoyad),
            new(ClaimTypes.Role, kullanici.Rol),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        if (kullanici.BagliOgretmenId.HasValue)
            claims.Add(new Claim(SessionKeys.BagliOgretmenId, kullanici.BagliOgretmenId.Value.ToString()));

        if (kullanici.BagliOgrenciId.HasValue)
            claims.Add(new Claim(SessionKeys.BagliOgrenciId, kullanici.BagliOgrenciId.Value.ToString()));

        var expireMinutes = _configuration.GetValue<int>("Jwt:AccessTokenExpireMinutes", 60);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expireMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }

    public async Task<RefreshToken?> SaveRefreshTokenAsync(int kullaniciId, string refreshToken)
    {
        // Eski refresh tokenları temizle
        var eskiTokenlar = await _context.RefreshTokenlar
            .Where(x => x.KullaniciId == kullaniciId)
            .ToListAsync();
        _context.RefreshTokenlar.RemoveRange(eskiTokenlar);

        var expireDays = _configuration.GetValue<int>("Jwt:RefreshTokenExpireDays", 30);

        var entity = new RefreshToken
        {
            KullaniciId = kullaniciId,
            Token = refreshToken,
            OlusturmaTarihi = DateTime.UtcNow,
            SonKullanmaTarihi = DateTime.UtcNow.AddDays(expireDays),
            KullanildiMi = false
        };

        _context.RefreshTokenlar.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<RefreshToken?> ValidateRefreshTokenAsync(string refreshToken)
    {
        return await _context.RefreshTokenlar
            .Include(x => x.Kullanici)
            .FirstOrDefaultAsync(x =>
                x.Token == refreshToken &&
                !x.KullanildiMi &&
                x.SonKullanmaTarihi > DateTime.UtcNow);
    }

    public async Task InvalidateRefreshTokenAsync(string refreshToken)
    {
        var token = await _context.RefreshTokenlar
            .FirstOrDefaultAsync(x => x.Token == refreshToken);

        if (token is not null)
        {
            token.KullanildiMi = true;
            await _context.SaveChangesAsync();
        }
    }
}
