using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OgrenciDersYonetim.Models.ApiDtos;
using OgrenciDersYonetim.Services;

namespace OgrenciDersYonetim.Controllers.Api;

[AllowAnonymous]
[Route("api/auth")]
public class AuthApiController : ApiBaseController
{
    private readonly AuthService _authService;
    private readonly JwtTokenService _jwtTokenService;
    private readonly IWebHostEnvironment _env;

    public AuthApiController(
        AuthService authService,
        JwtTokenService jwtTokenService,
        IWebHostEnvironment env)
    {
        _authService     = authService;
        _jwtTokenService = jwtTokenService;
        _env             = env;
    }

    /// <summary>
    /// Kullanıcı girişi → access + refresh token döner
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login([FromBody] LoginRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.UserName) || string.IsNullOrWhiteSpace(dto.Password))
            return BadRequest(ApiResponse<AuthResponseDto>.Fail("Kullanıcı adı ve şifre zorunludur."));

        var loginModel = new Models.ViewModels.LoginViewModel
        {
            UserName = dto.UserName,
            Password = dto.Password
        };

        try
        {
            var result = await _authService.LoginAsync(loginModel);

            if (!result.IsSuccess || result.Kullanici is null)
                return Unauthorized(ApiResponse<AuthResponseDto>.Fail(result.ErrorMessage));

            var kullanici = result.Kullanici;
            var accessToken  = _jwtTokenService.GenerateAccessToken(kullanici);
            var refreshToken = _jwtTokenService.GenerateRefreshToken();
            await _jwtTokenService.SaveRefreshTokenAsync(kullanici.Id, refreshToken);

            return Ok(ApiResponse<AuthResponseDto>.Ok(new AuthResponseDto
            {
                AccessToken      = accessToken,
                RefreshToken     = refreshToken,
                Rol              = kullanici.Rol,
                UserId           = kullanici.Id,
                AdSoyad          = kullanici.AdSoyad,
                UserName         = kullanici.UserName,
                BagliOgretmenId  = kullanici.BagliOgretmenId,
                BagliOgrenciId   = kullanici.BagliOgrenciId
            }));
        }
        catch (Microsoft.Data.SqlClient.SqlException) when (_env.IsDevelopment())
        {
            // ─── DEMO MOD: DB erişilemediğinde demo hesaplarla giriş ───
            var demoUsers = new[]
            {
                (user: "admin",              pass: "Admin123!",        rol: Helpers.UserRoles.Admin,    ad: "Demo Admin"),
                (user: "ogretmen",           pass: "Ogretmen123!",     rol: Helpers.UserRoles.Ogretmen, ad: "Demo Öğretmen"),
                (user: "ogrenci",            pass: "Ogrenci123!",      rol: Helpers.UserRoles.Ogrenci,  ad: "Demo Öğrenci"),
                // Öğretmen demo hesapları
                (user: "ogretmen.demo",      pass: "OgretmenDemo2026!",rol: Helpers.UserRoles.Ogretmen, ad: "Demo Öğretmen"),
                (user: "ogretmendemo",       pass: "OgretmenDemo2026!",rol: Helpers.UserRoles.Ogretmen, ad: "Demo Öğretmen"),
                // Gerçek kullanıcı hesapları (DB gelinceye kadar)
                (user: "sehiteminguner223",  pass: "OgrenciDemo2026!", rol: Helpers.UserRoles.Ogrenci,  ad: "Şehite Güner"),
            };
            var demo = demoUsers.FirstOrDefault(u =>
                u.user == dto.UserName && u.pass == dto.Password);

            if (demo == default)
                return Unauthorized(ApiResponse<AuthResponseDto>.Fail(
                    "[DEMO MOD] Kullanıcı adı veya şifre hatalı. DB erişilemediğinden demo hesaplar geçerli."));

            var demoKullanici = new Models.Entities.Kullanici
            {
                Id        = 1,
                UserName  = demo.user,
                AdSoyad   = demo.ad,
                Rol       = demo.rol,
                AktifMi   = true,
                Email     = $"{demo.user}@demo.local",
                PasswordHash = "",
                OlusturmaTarihi = DateTime.Now
            };
            var at = _jwtTokenService.GenerateAccessToken(demoKullanici);
            var rt = _jwtTokenService.GenerateRefreshToken();

            return Ok(ApiResponse<AuthResponseDto>.Ok(new AuthResponseDto
            {
                AccessToken = at,
                RefreshToken = rt,
                Rol    = demo.rol,
                UserId = 1,
                AdSoyad  = demo.ad,
                UserName = demo.user
            }));
        }
    }

    /// <summary>
    /// Refresh token ile yeni access token al
    /// </summary>
    [HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Refresh([FromBody] RefreshRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.RefreshToken))
            return BadRequest(ApiResponse<AuthResponseDto>.Fail("Refresh token zorunludur."));
        try
        {
            var tokenEntity = await _jwtTokenService.ValidateRefreshTokenAsync(dto.RefreshToken);
            if (tokenEntity is null)
                return Unauthorized(ApiResponse<AuthResponseDto>.Fail("Geçersiz veya süresi dolmuş refresh token."));

            var kullanici = tokenEntity.Kullanici;
            if (!kullanici.AktifMi)
                return Unauthorized(ApiResponse<AuthResponseDto>.Fail("Bu hesap pasif durumda."));

            await _jwtTokenService.InvalidateRefreshTokenAsync(dto.RefreshToken);
            var newAccessToken  = _jwtTokenService.GenerateAccessToken(kullanici);
            var newRefreshToken = _jwtTokenService.GenerateRefreshToken();
            await _jwtTokenService.SaveRefreshTokenAsync(kullanici.Id, newRefreshToken);

            return Ok(ApiResponse<AuthResponseDto>.Ok(new AuthResponseDto
            {
                AccessToken      = newAccessToken,
                RefreshToken     = newRefreshToken,
                Rol              = kullanici.Rol,
                UserId           = kullanici.Id,
                AdSoyad          = kullanici.AdSoyad,
                UserName         = kullanici.UserName,
                BagliOgretmenId  = kullanici.BagliOgretmenId,
                BagliOgrenciId   = kullanici.BagliOgrenciId
            }));
        }
        catch (Microsoft.Data.SqlClient.SqlException) when (_env.IsDevelopment())
        {
            // DB yoksa access token'i JWT'den okuyarak yenile
            return Unauthorized(ApiResponse<AuthResponseDto>.Fail("[DEMO MOD] Token yenileme değil, lütfen tekrar giriş yap."));
        }
    }

    /// <summary>
    /// Çıkış — refresh token'ı geçersiz kıl
    /// </summary>
    [HttpPost("logout")]
    public async Task<ActionResult<ApiResponse>> Logout([FromBody] RefreshRequestDto dto)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(dto.RefreshToken))
                await _jwtTokenService.InvalidateRefreshTokenAsync(dto.RefreshToken);
        }
        catch (Microsoft.Data.SqlClient.SqlException) when (_env.IsDevelopment())
        {
            // DB yoksa sessizce geç; token zaten bellekte geçersiz
        }
        return Ok(ApiResponse.Ok("Çıkış başarılı."));
    }
}
