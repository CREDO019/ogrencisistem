using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OgrenciDersYonetim.Helpers;

namespace OgrenciDersYonetim.Filters;

public class SessionAuthorizeAttribute : ActionFilterAttribute
{
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var userId = context.HttpContext.Session.GetInt32(SessionKeys.UserId);
        if (!userId.HasValue)
        {
            context.HttpContext.Session.Clear();

            if (context.HttpContext.User.Identity?.IsAuthenticated == true)
            {
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }

            context.Result = new RedirectToActionResult("Login", "Account", null);
            return;
        }

        await next();
    }
}
