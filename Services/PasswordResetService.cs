using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.Entities;

namespace OgrenciDersYonetim.Services;

public class PasswordResetService
{
    private static readonly TimeSpan TokenLifetime = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan RequestCooldown = TimeSpan.FromMinutes(5);

    private readonly AppDbContext _context;
    private readonly PasswordHasherService _passwordHasherService;
    private readonly IEmailSender _emailSender;
    private readonly ILogger<PasswordResetService> _logger;
    private readonly string _siteDomain;
    private readonly string _supportEmail;

    public PasswordResetService(
        AppDbContext context,
        PasswordHasherService passwordHasherService,
        IEmailSender emailSender,
        IConfiguration configuration,
        ILogger<PasswordResetService> logger)
    {
        _context = context;
        _passwordHasherService = passwordHasherService;
        _emailSender = emailSender;
        _logger = logger;
        _siteDomain = configuration["Site:Domain"]?.Trim() ?? "ogrencisistem.com";
        _supportEmail = configuration["Site:SupportEmail"]?.Trim() ?? "destek@ogrencisistem.com";
    }

    public async Task RequestResetAsync(string userNameOrEmail, Func<string, string> resetLinkFactory)
    {
        var now = DateTime.UtcNow;
        var normalizedValue = userNameOrEmail.Trim().ToLowerInvariant();

        await DeleteExpiredTokensAsync(now);

        var kullanici = await _context.Kullanicilar
            .FirstOrDefaultAsync(x =>
                x.AktifMi &&
                (x.Rol == UserRoles.Admin || x.Rol == UserRoles.Ogrenci || x.Rol == UserRoles.Ogretmen) &&
                (x.UserName == userNameOrEmail.Trim() || x.Email == normalizedValue));

        if (kullanici is null)
        {
            return;
        }

        var cooldownLimit = now.Subtract(RequestCooldown);
        var hasRecentRequest = await _context.PasswordResetTokens
            .AnyAsync(x =>
                x.KullaniciId == kullanici.Id &&
                x.UsedAtUtc == null &&
                x.CreatedAtUtc >= cooldownLimit &&
                x.ExpiresAtUtc > now);

        if (hasRecentRequest)
        {
            return;
        }

        await _context.PasswordResetTokens
            .Where(x => x.KullaniciId == kullanici.Id && x.UsedAtUtc == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.UsedAtUtc, now));

        var rawToken = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(48));
        var token = new PasswordResetToken
        {
            KullaniciId = kullanici.Id,
            TokenHash = HashToken(rawToken),
            CreatedAtUtc = now,
            ExpiresAtUtc = now.Add(TokenLifetime)
        };

        _context.PasswordResetTokens.Add(token);
        await _context.SaveChangesAsync();

        var resetLink = resetLinkFactory(rawToken);
        var emailBody = BuildResetEmailBody(kullanici.AdSoyad, resetLink);

        try
        {
            await _emailSender.SendAsync(kullanici.Email, "Şifre Sıfırlama Talebi", emailBody);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Sifre sifirlama e-postasi gonderilemedi. KullaniciId: {KullaniciId}", kullanici.Id);
        }
    }

    public async Task<PasswordResetResult> ResetPasswordAsync(string rawToken, string newPassword)
    {
        var now = DateTime.UtcNow;
        var tokenHash = HashToken(rawToken);

        if (!PasswordPolicy.TryValidate(newPassword, out var passwordError))
        {
            return PasswordResetResult.Fail(passwordError);
        }

        await DeleteExpiredTokensAsync(now);

        var resetToken = await _context.PasswordResetTokens
            .Include(x => x.Kullanici)
            .FirstOrDefaultAsync(x =>
                x.TokenHash == tokenHash &&
                x.UsedAtUtc == null &&
                x.ExpiresAtUtc > now);

        if (resetToken is null)
        {
            return PasswordResetResult.Fail("Şifre sıfırlama bağlantısı geçersiz veya süresi dolmuş.");
        }

        if (resetToken.Kullanici.Rol != UserRoles.Ogrenci && resetToken.Kullanici.Rol != UserRoles.Ogretmen)
        {
            return PasswordResetResult.Fail("Bu hesap için şifre sıfırlama kullanılamaz.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        resetToken.Kullanici.PasswordHash = _passwordHasherService.HashPassword(newPassword);

        await _context.PasswordResetTokens
            .Where(x => x.KullaniciId == resetToken.KullaniciId && x.UsedAtUtc == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.UsedAtUtc, now));

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return PasswordResetResult.Success();
    }

    private async Task DeleteExpiredTokensAsync(DateTime now)
    {
        await _context.PasswordResetTokens
            .Where(x => x.ExpiresAtUtc <= now.AddDays(-1))
            .ExecuteDeleteAsync();
    }

    private static string HashToken(string rawToken)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));
        return Convert.ToBase64String(bytes);
    }

    private string BuildResetEmailBody(string adSoyad, string resetLink)
    {
        var safeName = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(adSoyad) ? "Kullanıcı" : adSoyad);
        var safeLink = WebUtility.HtmlEncode(resetLink);
        var safeSiteDomain = WebUtility.HtmlEncode(_siteDomain);
        var safeSupportEmail = WebUtility.HtmlEncode(_supportEmail);

        return $"""
            <!DOCTYPE html>
            <html lang="tr">
            <body style="margin:0;padding:0;background-color:#f4f7fb;font-family:Arial,Helvetica,sans-serif;color:#1f2937;">
                <div style="display:none;max-height:0;overflow:hidden;opacity:0;">
                    Şifre sıfırlama bağlantınız 30 dakika boyunca geçerlidir.
                </div>

                <table role="presentation" cellpadding="0" cellspacing="0" border="0" width="100%" style="background-color:#f4f7fb;">
                    <tr>
                        <td align="center" style="padding:32px 16px;">
                            <table role="presentation" cellpadding="0" cellspacing="0" border="0" width="100%" style="max-width:640px;background-color:#ffffff;border:1px solid #e5e7eb;border-radius:16px;overflow:hidden;">
                                <tr>
                                    <td style="padding:28px 32px;background-color:#0f172a;color:#ffffff;">
                                        <div style="font-size:12px;letter-spacing:0.08em;text-transform:uppercase;opacity:0.78;">{safeSiteDomain}</div>
                                        <div style="margin-top:8px;font-size:28px;font-weight:700;line-height:1.25;">Şifre Sıfırlama Talebi</div>
                                        <div style="margin-top:10px;font-size:14px;line-height:1.6;color:#dbe4ff;">
                                            Öğrenci Ders Yönetim Sistemi hesabınız için güvenli şifre yenileme bağlantısı oluşturuldu.
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="padding:32px;">
                                        <p style="margin:0 0 16px;font-size:16px;line-height:1.7;">Merhaba {safeName},</p>
                                        <p style="margin:0 0 16px;font-size:16px;line-height:1.7;">
                                            Hesabınız için bir şifre sıfırlama talebi alındı. Şifrenizi yenilemek için aşağıdaki butonu kullanın.
                                        </p>

                                        <table role="presentation" cellpadding="0" cellspacing="0" border="0" style="margin:24px 0;">
                                            <tr>
                                                <td align="center" bgcolor="#2563eb" style="border-radius:10px;">
                                                    <a href="{safeLink}" style="display:inline-block;padding:14px 28px;font-size:16px;font-weight:700;line-height:1.2;color:#ffffff;text-decoration:none;">
                                                        Şifreyi Yenile
                                                    </a>
                                                </td>
                                            </tr>
                                        </table>

                                        <table role="presentation" cellpadding="0" cellspacing="0" border="0" width="100%" style="margin:0 0 24px;background-color:#f8fafc;border:1px solid #e5e7eb;border-radius:12px;">
                                            <tr>
                                                <td style="padding:18px 20px;">
                                                    <p style="margin:0 0 8px;font-size:14px;font-weight:700;color:#111827;">Güvenlik notu</p>
                                                    <p style="margin:0;font-size:14px;line-height:1.7;color:#4b5563;">
                                                        Bu bağlantı yalnızca 30 dakika geçerlidir ve tek kullanımlıktır. Talebi siz oluşturmadıysanız bu e-postayı dikkate almayın.
                                                    </p>
                                                </td>
                                            </tr>
                                        </table>

                                        <p style="margin:0 0 10px;font-size:14px;line-height:1.7;color:#4b5563;">
                                            Buton çalışmazsa aşağıdaki bağlantıyı tarayıcınıza yapıştırabilirsiniz:
                                        </p>
                                        <p style="margin:0 0 24px;word-break:break-word;">
                                            <a href="{safeLink}" style="font-size:14px;line-height:1.7;color:#2563eb;text-decoration:none;">{safeLink}</a>
                                        </p>

                                        <p style="margin:0;font-size:14px;line-height:1.7;color:#4b5563;">
                                            Destek: <a href="mailto:{safeSupportEmail}" style="color:#2563eb;text-decoration:none;">{safeSupportEmail}</a>
                                        </p>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </body>
            </html>
            """;
    }
}

public class PasswordResetResult
{
    public bool IsSuccess { get; private set; }
    public string ErrorMessage { get; private set; } = string.Empty;

    public static PasswordResetResult Success()
    {
        return new PasswordResetResult { IsSuccess = true };
    }

    public static PasswordResetResult Fail(string errorMessage)
    {
        return new PasswordResetResult
        {
            IsSuccess = false,
            ErrorMessage = errorMessage
        };
    }
}
