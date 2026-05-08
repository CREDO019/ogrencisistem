using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OgrenciDersYonetim.Data;
using OgrenciDersYonetim.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var siteBaseUrl = builder.Configuration["Site:BaseUrl"]?.Trim();
var siteDomain = builder.Configuration["Site:Domain"]?.Trim();
var applyMigrationsOnStartup = builder.Configuration.GetValue<bool>(
    "Database:ApplyMigrationsOnStartup",
    defaultValue: builder.Environment.IsDevelopment());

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
    .AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    })
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Home/AccessDenied";
        options.LogoutPath = "/Account/Logout";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.Name = ".OgrenciDersYonetim.Auth";
    })
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        var secret = builder.Configuration["Jwt:Secret"] ?? "fallback-secret-key-32-characters!!";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
            ClockSkew = TimeSpan.FromSeconds(30)
        };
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
builder.Services.AddScoped<JwtTokenService>();
builder.Services.AddSingleton<AdresJsonService>();

// CORS — Flutter emülatör ve geliştirme ortamı için
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("MobilPolicy", policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (applyMigrationsOnStartup)
{
    await using var scope = app.Services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// API isteklerinde DB hatalarını JSON olarak döndür
app.Use(async (context, next) =>
{
    try { await next(); }
    catch (Microsoft.Data.SqlClient.SqlException sqlEx)
        when (context.Request.Path.StartsWithSegments("/api"))
    {
        context.Response.StatusCode = 503;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new
        {
            success = false,
            message = "Veritabanı bağlantı hatası. Lütfen daha sonra tekrar deneyin.",
            detail = app.Environment.IsDevelopment() ? sqlEx.Message : null
        });
    }
});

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

app.UseCors("MobilPolicy");
app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    app = "OgrenciDersYonetim",
    environment = app.Environment.EnvironmentName
})).AllowAnonymous();

app.MapControllers(); // API route'ları ([ApiController] attribute'lu)

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
