using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OgrenciDersYonetim.Helpers;

namespace OgrenciDersYonetim.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public abstract class ApiBaseController : ControllerBase
{
    protected int? GetUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? User.FindFirstValue(JwtRegisteredClaimNames_Sub);
        return int.TryParse(sub, out var id) ? id : null;
    }

    protected int? GetBagliOgretmenId()
    {
        var val = User.FindFirstValue(SessionKeys.BagliOgretmenId);
        return int.TryParse(val, out var id) ? id : null;
    }

    protected int? GetBagliOgrenciId()
    {
        var val = User.FindFirstValue(SessionKeys.BagliOgrenciId);
        return int.TryParse(val, out var id) ? id : null;
    }

    protected string? GetRol()
        => User.FindFirstValue(ClaimTypes.Role);

    protected bool IsProjectAdmin() => GetRol() == UserRoles.ProjeAdmin;
    protected bool IsAdmin() => GetRol() == UserRoles.Admin;
    protected bool IsOgretmen() => GetRol() == UserRoles.Ogretmen;
    protected bool IsOgrenci() => GetRol() == UserRoles.Ogrenci;
    protected bool HasAdminPanelAccess() => IsAdmin() || IsProjectAdmin();

    // JWT claim adını string sabit olarak kullan
    private const string JwtRegisteredClaimNames_Sub = "sub";
}
