using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OgrenciDersYonetim.Helpers;
using OgrenciDersYonetim.Models.Entities;
using OgrenciDersYonetim.Models.ViewModels;
using OgrenciDersYonetim.Services;

namespace OgrenciDersYonetim.Controllers;

[Authorize]
public class AccountController : Controller
{
    private readonly AuthService _authService;
    private readonly PasswordResetService _passwordResetService;
    private readonly IConfiguration _configuration;

    public AccountController(
        AuthService authService,
        PasswordResetService passwordResetService,
        IConfiguration configuration)
    {
        _authService = authService;
        _passwordResetService = passwordResetService;
        _configuration = configuration;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToRoleHome(HttpContext.Session.GetString(SessionKeys.Rol));
        }

        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.LoginAsync(model);
        if (!result.IsSuccess || result.Kullanici is null)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            return View(model);
        }

        await SignInUserAsync(result.Kullanici);

        return RedirectToRoleHome(result.Kullanici.Rol);
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Register()
    {
        if (!await CanAccessRegisterAsync())
        {
            return RedirectToAction(nameof(Login));
        }

        if (User.Identity?.IsAuthenticated == true && !User.HasAdminPanelAccess())
        {
            return RedirectToRoleHome(HttpContext.Session.GetString(SessionKeys.Rol));
        }

        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!await CanAccessRegisterAsync())
        {
            return RedirectToAction(nameof(Login));
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.RegisterAsync(model);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            return View(model);
        }

        TempData["SuccessMessage"] = "Kayit islemi basarili. Giris yapabilirsiniz.";
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ForgotPassword()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToRoleHome(HttpContext.Session.GetString(SessionKeys.Rol));
        }

        return View(new ForgotPasswordViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToRoleHome(HttpContext.Session.GetString(SessionKeys.Rol));
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _passwordResetService.RequestResetAsync(
            model.UserNameOrEmail,
            BuildPasswordResetLink);

        return RedirectToAction(nameof(ForgotPasswordConfirmation));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ForgotPasswordConfirmation()
    {
        return View();
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ResetPassword(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return RedirectToAction(nameof(Login));
        }

        return View(new ResetPasswordViewModel { Token = token });
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _passwordResetService.ResetPasswordAsync(model.Token, model.Password);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            return View(model);
        }

        return RedirectToAction(nameof(ResetPasswordConfirmation));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult ResetPasswordConfirmation()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        Response.Cookies.Delete(".OgrenciDersYonetim.Auth");
        Response.Cookies.Delete(".OgrenciDersYonetim.Session");
        Response.Headers.CacheControl = "no-store, no-cache, must-revalidate, max-age=0";
        Response.Headers.Pragma = "no-cache";
        Response.Headers.Expires = "0";

        return RedirectToAction(nameof(Login));
    }

    private async Task SignInUserAsync(Kullanici kullanici)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
            new(ClaimTypes.Name, kullanici.UserName),
            new(ClaimTypes.GivenName, kullanici.AdSoyad),
            new(ClaimTypes.Role, kullanici.Rol)
        };

        if (kullanici.BagliOgretmenId.HasValue)
        {
            claims.Add(new Claim(SessionKeys.BagliOgretmenId, kullanici.BagliOgretmenId.Value.ToString()));
        }

        if (kullanici.BagliOgrenciId.HasValue)
        {
            claims.Add(new Claim(SessionKeys.BagliOgrenciId, kullanici.BagliOgrenciId.Value.ToString()));
        }

        var claimsIdentity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            claimsPrincipal);

        HttpContext.Session.SetInt32(SessionKeys.UserId, kullanici.Id);
        HttpContext.Session.SetString(SessionKeys.UserName, kullanici.UserName);
        HttpContext.Session.SetString(SessionKeys.AdSoyad, kullanici.AdSoyad);
        HttpContext.Session.SetString(SessionKeys.Rol, kullanici.Rol);

        if (kullanici.BagliOgretmenId.HasValue)
        {
            HttpContext.Session.SetInt32(SessionKeys.BagliOgretmenId, kullanici.BagliOgretmenId.Value);
        }
        else
        {
            HttpContext.Session.Remove(SessionKeys.BagliOgretmenId);
        }

        if (kullanici.BagliOgrenciId.HasValue)
        {
            HttpContext.Session.SetInt32(SessionKeys.BagliOgrenciId, kullanici.BagliOgrenciId.Value);
        }
        else
        {
            HttpContext.Session.Remove(SessionKeys.BagliOgrenciId);
        }
    }

    private async Task<bool> CanAccessRegisterAsync()
    {
        var hasAnyUser = await _authService.HasAnyUserAsync();

        if (!hasAnyUser)
        {
            return true;
        }

        return User.Identity?.IsAuthenticated == true && User.HasAdminPanelAccess();
    }

    private IActionResult RedirectToRoleHome(string? rol)
    {
        return rol switch
        {
            UserRoles.ProjeAdmin => RedirectToAction("AdminDashboard", "Home"),
            UserRoles.Admin => RedirectToAction("AdminDashboard", "Home"),
            UserRoles.Ogretmen => RedirectToAction("TeacherDashboard", "Home"),
            UserRoles.Ogrenci => RedirectToAction("StudentDashboard", "Home"),
            _ => RedirectToAction(nameof(Login))
        };
    }

    private string BuildPasswordResetLink(string token)
    {
        var configuredBaseUrl = _configuration["Site:BaseUrl"];
        var encodedToken = UrlEncoder.Default.Encode(token);

        if (!string.IsNullOrWhiteSpace(configuredBaseUrl))
        {
            return $"{configuredBaseUrl.TrimEnd('/')}/Account/ResetPassword?token={encodedToken}";
        }

        return Url.Action(
            nameof(ResetPassword),
            "Account",
            new { token },
            Request.Scheme,
            Request.Host.Value) ?? $"/Account/ResetPassword?token={encodedToken}";
    }
}
