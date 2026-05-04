using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.Entities;
using OgrenciDersYonetim.Models.ViewModels;

namespace OgrenciDersYonetim.Services;

public class AuthService
{
    private readonly AppDbContext _context;
    private readonly PasswordHasherService _passwordHasherService;

    public AuthService(AppDbContext context, PasswordHasherService passwordHasherService)
    {
        _context = context;
        _passwordHasherService = passwordHasherService;
    }

    public async Task<AuthResult> RegisterAsync(RegisterViewModel model)
    {
        if (!PasswordPolicy.TryValidate(model.Password, out var passwordError))
        {
            return AuthResult.Fail(passwordError);
        }

        var userName = model.UserName.Trim();
        var email = model.Email.Trim().ToLowerInvariant();

        var userNameExists = await _context.Kullanicilar
            .AnyAsync(x => x.UserName == userName);

        if (userNameExists)
        {
            return AuthResult.Fail("Bu kullanici adi zaten kullaniliyor.");
        }

        var emailExists = await _context.Kullanicilar
            .AnyAsync(x => x.Email == email);

        if (emailExists)
        {
            return AuthResult.Fail("Bu e-posta adresi zaten kullaniliyor.");
        }

        var kullanici = new Kullanici
        {
            AdSoyad = model.AdSoyad.Trim(),
            UserName = userName,
            Email = email,
            PasswordHash = _passwordHasherService.HashPassword(model.Password),
            OlusturmaTarihi = DateTime.Now,
            Rol = Helpers.UserRoles.Admin,
            AktifMi = true
        };

        _context.Kullanicilar.Add(kullanici);
        await _context.SaveChangesAsync();

        return AuthResult.Success(kullanici);
    }

    public async Task<AuthResult> LoginAsync(LoginViewModel model)
    {
        var userName = model.UserName.Trim();

        var kullanici = await _context.Kullanicilar
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserName == userName);

        if (kullanici is null)
        {
            return AuthResult.Fail("Kullanici adi veya sifre hatali.");
        }

        if (!kullanici.AktifMi)
        {
            return AuthResult.Fail("Bu hesap pasif durumdadir.");
        }

        var isPasswordValid = _passwordHasherService.VerifyPassword(model.Password, kullanici.PasswordHash);
        if (!isPasswordValid)
        {
            return AuthResult.Fail("Kullanici adi veya sifre hatali.");
        }

        if (kullanici.Rol == Helpers.UserRoles.Ogretmen && !kullanici.BagliOgretmenId.HasValue)
        {
            return AuthResult.Fail("Ogretmen hesabi bagli profile sahip degil.");
        }

        if (kullanici.Rol == Helpers.UserRoles.Ogrenci && !kullanici.BagliOgrenciId.HasValue)
        {
            return AuthResult.Fail("Ogrenci hesabi bagli profile sahip degil.");
        }

        return AuthResult.Success(kullanici);
    }

    public async Task<bool> HasAnyUserAsync()
    {
        return await _context.Kullanicilar.AnyAsync();
    }
}

public class AuthResult
{
    public bool IsSuccess { get; private set; }
    public string ErrorMessage { get; private set; } = string.Empty;
    public Kullanici? Kullanici { get; private set; }

    public static AuthResult Success(Kullanici kullanici)
    {
        return new AuthResult
        {
            IsSuccess = true,
            Kullanici = kullanici
        };
    }

    public static AuthResult Fail(string errorMessage)
    {
        return new AuthResult
        {
            IsSuccess = false,
            ErrorMessage = errorMessage
        };
    }
}
