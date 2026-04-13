using System.Security.Claims;
using System.Text;
using MarketplaceFusion.Application.Abstractions;
using MarketplaceFusion.Application.Services;
using MarketplaceFusion.Infrastructure.DependencyInjection;
using MarketplaceFusion.Infrastructure.Persistence.Sql;
using MarketplaceFusion.Web.Contracts;
using MarketplaceFusion.Web.Security;
using MarketplaceFusion.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/");
    options.Conventions.AllowAnonymousToPage("/Auth/Login");
    options.Conventions.AllowAnonymousToPage("/Error");
});

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<TrendyolEndpointService>();
builder.Services.AddMarketplaceFusionSqlServerCore(builder.Configuration);
builder.Services.AddHttpClient();

var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
if (string.IsNullOrWhiteSpace(jwtOptions.SecretKey) || jwtOptions.SecretKey.Length < 32)
{
    throw new InvalidOperationException("appsettings.json icindeki Jwt:SecretKey en az 32 karakter olmali.");
}

var jwtKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey));

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    })
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/Login";
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(12);
    })
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = jwtKey,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ApiJwt", policy =>
    {
        policy.AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme);
        policy.RequireAuthenticatedUser();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<SqlDatabaseInitializer>();
    await initializer.InitializeAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/api/auth/register", async (AuthRegisterRequest request, AuthService authService) =>
{
    var (success, message) = await authService.RegisterAsync(
        request.Username,
        request.Password,
        request.DisplayName,
        request.Role);

    if (!success)
    {
        return Results.BadRequest(new { message });
    }

    return Results.Ok(new { message });
}).AllowAnonymous();

app.MapPost("/api/auth/login", async (AuthLoginRequest request, AuthService authService) =>
{
    var token = await authService.LoginAsync(request.Username, request.Password);
    if (token is null)
    {
        return Results.Unauthorized();
    }

    return Results.Ok(token);
}).AllowAnonymous();

app.MapGet("/api/auth/me", (ClaimsPrincipal user) =>
{
    var username = user.Identity?.Name ?? user.FindFirstValue(ClaimTypes.Name) ?? "unknown";
    var role = user.FindFirstValue(ClaimTypes.Role) ?? "unknown";
    var userId = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
    return Results.Ok(new { userId, username, role });
}).RequireAuthorization("ApiJwt");

app.MapRazorPages();
app.Run();
