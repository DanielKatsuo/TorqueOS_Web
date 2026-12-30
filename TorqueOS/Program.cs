using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Security.Claims;
using TorqueOS.Authorization;
using TorqueOS.Models.Utils;
using TorqueOS_Domain.Entities;
using TorqueOS_Domain.Interfaces.Services;
using TorqueOS_Infra.Data;
using TorqueOS_Infra.Extensions;
using TorqueOS_Services.Extensions;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// Garante cultura pt-BR (R$, vírgula decimal e datas BR) em servidores Linux / Docker
var culturaPtBr = new CultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentCulture = culturaPtBr;
CultureInfo.DefaultThreadCurrentUICulture = culturaPtBr;

var builder = WebApplication.CreateBuilder(args);

// Compatibilidade com porta dinâmica injetada pelo Render (variável PORT)
var renderPort = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(renderPort))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{renderPort}");
}

// Add services to the container.
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantProvider, HttpTenantProvider>();
builder.Services.AddScoped<IAuthorizationHandler, ModuloAuthorizationHandler>();

builder.Services.AddControllersWithViews(options =>
{
    options.ModelBinderProviders.Insert(0, new DecimalModelBinderProvider());
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});
builder.Services.AddAutoMapper(cfg => { }, typeof(Program));
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddServices(builder.Configuration);

var cookieSecurePolicy = builder.Environment.IsDevelopment()
    ? CookieSecurePolicy.SameAsRequest
    : CookieSecurePolicy.Always;

// Configuração de Autenticação via Cookie com validação de EmpresaId, IsDono e SecurityStamp
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "TorqueOS.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = cookieSecurePolicy;
        options.LoginPath = "/Seguranca/Login";
        options.LogoutPath = "/Seguranca/Logout";
        options.AccessDeniedPath = "/Seguranca/AcessoNegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Events = new CookieAuthenticationEvents
        {
            OnValidatePrincipal = async context =>
            {
                var userIdStr = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                var empresaIdStr = context.Principal?.FindFirstValue(TorqueClaimTypes.EmpresaId);
                var stampClaim = context.Principal?.FindFirstValue(TorqueClaimTypes.SecurityStamp);
                var roleClaim = context.Principal?.FindFirstValue(ClaimTypes.Role);
                var isDonoClaim = string.Equals(
                    context.Principal?.FindFirstValue(TorqueClaimTypes.IsDono),
                    "true",
                    StringComparison.OrdinalIgnoreCase);

                if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out var userId) ||
                    string.IsNullOrEmpty(empresaIdStr) || !int.TryParse(empresaIdStr, out var empresaId) ||
                    empresaId <= 0 ||
                    string.IsNullOrEmpty(stampClaim))
                {
                    context.RejectPrincipal();
                    await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    return;
                }

                var db = context.HttpContext.RequestServices.GetRequiredService<DataContext>();
                var usuario = await db.Usuario
                    .IgnoreQueryFilters()
                    .AsNoTracking()
                    .Where(u => u.ID_Usuario == userId)
                    .Select(u => new
                    {
                        u.Ativo,
                        u.EmpresaId,
                        EmpresaAtiva = u.Empresa != null && u.Empresa.Ativo,
                        u.SecurityStamp,
                        u.Perfil,
                        u.IsDono
                    })
                    .FirstOrDefaultAsync();

                var perfilEsperado = usuario?.IsDono == true ? "Admin" : (usuario?.Perfil ?? "Operador");

                if (usuario == null ||
                    !usuario.Ativo ||
                    !usuario.EmpresaAtiva ||
                    usuario.EmpresaId != empresaId ||
                    usuario.IsDono != isDonoClaim ||
                    !string.Equals(usuario.SecurityStamp, stampClaim, StringComparison.Ordinal) ||
                    !string.Equals(perfilEsperado, roleClaim ?? "Operador", StringComparison.Ordinal))
                {
                    context.RejectPrincipal();
                    await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                }
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));

    foreach (var modulo in ModuloSistemaHelper.Todos)
    {
        options.AddPolicy(
            ModuloSistemaHelper.PolicyName(modulo),
            policy => policy.Requirements.Add(new ModuloRequirement(modulo)));
    }
});

builder.Services.AddAntiforgery(options =>
{
    options.Cookie.Name = "TorqueOS.Antiforgery";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = cookieSecurePolicy;
    options.HeaderName = "RequestVerificationToken";
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culturaPtBr),
    SupportedCultures = [culturaPtBr],
    SupportedUICultures = [culturaPtBr]
});

app.UseForwardedHeaders();

// Cabeçalhos de segurança HTTP (anti-clickjacking, nosniff, referrer-policy, CSP base)
app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {
        var headers = context.Response.Headers;
        headers.TryAdd("X-Frame-Options", "DENY");
        headers.TryAdd("X-Content-Type-Options", "nosniff");
        headers.TryAdd("Referrer-Policy", "strict-origin-when-cross-origin");
        headers.TryAdd("Permissions-Policy", "camera=(), microphone=(), geolocation=()");
        headers.TryAdd("Content-Security-Policy",
            "default-src 'self'; " +
            "script-src 'self' 'unsafe-inline' https://cdn.tailwindcss.com https://cdn.jsdelivr.net; " +
            "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com https://cdn.jsdelivr.net; " +
            "font-src 'self' https://fonts.gstatic.com data:; " +
            "img-src 'self' data:; " +
            "connect-src 'self'; " +
            "frame-ancestors 'none'; " +
            "base-uri 'self'; " +
            "form-action 'self';");
        return Task.CompletedTask;
    });
    await next();
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// O proxy de borda do Render já força HTTPS externamente; evitar redirect 307 em health checks internos
if (string.IsNullOrWhiteSpace(renderPort))
{
    app.UseHttpsRedirection();
}
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "ok" })).AllowAnonymous();

app.MapGet("/health/db", async (
    HttpContext httpContext,
    DataContext db,
    IConfiguration config,
    ILoggerFactory loggerFactory,
    CancellationToken ct) =>
{
    var expectedToken = config["HealthCheck:Token"] ?? Environment.GetEnvironmentVariable("HEALTH_CHECK_TOKEN");
    if (!string.IsNullOrWhiteSpace(expectedToken))
    {
        var providedToken = httpContext.Request.Headers["X-Health-Token"].FirstOrDefault() ?? string.Empty;
        var expectedBytes = System.Text.Encoding.UTF8.GetBytes(expectedToken);
        var providedBytes = System.Text.Encoding.UTF8.GetBytes(providedToken);
        if (expectedBytes.Length != providedBytes.Length ||
            !System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(expectedBytes, providedBytes))
        {
            return Results.Unauthorized();
        }
    }

    try
    {
        await db.Database.ExecuteSqlRawAsync("SELECT 1", ct);
        return Results.Ok(new
        {
            status = "ok",
            database = "reachable",
            timestampUtc = DateTime.UtcNow
        });
    }
    catch (Exception ex)
    {
        loggerFactory.CreateLogger("HealthCheck").LogError(ex, "Falha no health check do banco de dados.");
        return Results.Json(
            new
            {
                status = "unhealthy",
                database = "unreachable",
                timestampUtc = DateTime.UtcNow
            },
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
}).AllowAnonymous();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Aplica migrations pendentes e executa inicialização segura (seed admin + ambiente demo)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<DataContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasherService>();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");
    if (context.Database.IsRelational())
    {
        await context.Database.MigrateAsync();
    }
    await DbInitializer.SeedAdminAsync(context, hasher, builder.Configuration, logger);
}

app.Run();
