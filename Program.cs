using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Services;

var builder = WebApplication.CreateBuilder(args);
var siteBaseUrl = builder.Configuration["Site:BaseUrl"]?.Trim();
var siteDomain = builder.Configuration["Site:Domain"]?.Trim();
var applyMigrationsOnStartup = builder.Environment.IsDevelopment() ||
    builder.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup");

if (!builder.Environment.IsDevelopment())
{
    if (string.IsNullOrWhiteSpace(siteBaseUrl))
    {
        throw new InvalidOperationException("Canlı ortamda Site:BaseUrl ayarı zorunludur.");
    }

    if (string.IsNullOrWhiteSpace(siteDomain))
    {
        throw new InvalidOperationException("Canlı ortamda Site:Domain ayarı zorunludur.");
    }

    if (!Uri.TryCreate(siteBaseUrl, UriKind.Absolute, out var siteUri) ||
        !string.Equals(siteUri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
    {
        throw new InvalidOperationException("Canlı ortamda Site:BaseUrl mutlak bir HTTPS adresi olmalıdır.");
    }

    if (!string.Equals(siteUri.Host, siteDomain, StringComparison.OrdinalIgnoreCase))
    {
        throw new InvalidOperationException("Site:BaseUrl host değeri Site:Domain ile aynı olmalıdır.");
    }
}

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new ResponseCacheAttribute
    {
        NoStore = true,
        Location = ResponseCacheLocation.None
    });
});
builder.Services.AddDistributedMemoryCache();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".OgrenciDersYonetim.Session";
});

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Home/AccessDenied";
        options.LogoutPath = "/Account/Logout";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.Name = ".OgrenciDersYonetim.Auth";
    });

builder.Services.AddAuthorization();
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto |
        ForwardedHeaders.XForwardedHost;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});
builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection("Smtp"));
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<PasswordHasherService>();
builder.Services.AddScoped<PasswordResetService>();
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<NotHesaplamaService>();
builder.Services.AddScoped<ProfilFotografService>();
builder.Services.AddScoped<HaftalikDersNotuDosyaService>();
builder.Services.AddSingleton<AdresJsonService>();

var app = builder.Build();

if (applyMigrationsOnStartup)
{
    await using var scope = app.Services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseForwardedHeaders();

if (!app.Environment.IsDevelopment())
{
    app.Use(async (context, next) =>
    {
        if (!string.IsNullOrWhiteSpace(siteDomain) &&
            string.Equals(context.Request.Host.Host, $"www.{siteDomain}", StringComparison.OrdinalIgnoreCase))
        {
            var redirectUrl = $"https://{siteDomain}{context.Request.PathBase}{context.Request.Path}{context.Request.QueryString}";
            context.Response.Redirect(redirectUrl, permanent: true);
            return;
        }

        await next();
    });

    app.UseHttpsRedirection();
}

app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
