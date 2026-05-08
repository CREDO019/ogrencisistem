using System.Security.Claims;

namespace OgrenciDersYonetim.Helpers;

public static class RoleAccessExtensions
{
    public static bool IsProjectAdmin(this ClaimsPrincipal user)
        => user.IsInRole(UserRoles.ProjeAdmin);

    public static bool HasAdminPanelAccess(this ClaimsPrincipal user)
        => user.IsInRole(UserRoles.Admin) || user.IsInRole(UserRoles.ProjeAdmin);

    public static string ToDisplayRole(this string? rol)
    {
        return rol switch
        {
            UserRoles.ProjeAdmin => "Proje Admin",
            UserRoles.Admin => "Ogrenci Isleri",
            UserRoles.Ogretmen => "Ogretmen",
            UserRoles.Ogrenci => "Ogrenci",
            _ => rol ?? string.Empty
        };
    }
}
