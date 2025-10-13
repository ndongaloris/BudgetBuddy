// ================================================================
// File: Program.cs
// Description: Application entry point configuring Identity, EF Core, 
// Razor Pages, Blazor Server, and external authentication (Google + GitHub)
// ================================================================

using BudgetBuddy.Data;
using BudgetBuddy.Models;
using BudgetBuddy.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AspNet.Security.OAuth.GitHub;
using Microsoft.AspNetCore.HttpOverrides;

using System.Globalization;
using Microsoft.AspNetCore.Localization;


var builder = WebApplication.CreateBuilder(args);

// ================================================================
// 🚀 RENDER.COM COMPATIBILITY - Conditional for deployment only
// ================================================================
if (!builder.Environment.IsDevelopment())
{
    builder.WebHost.UseUrls("http://0.0.0.0:10000");
}

// ================================================================
// 🚀 CRITICAL: Forwarded Headers for Render OAuth Redirects
// ================================================================
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

// ================================================================
// 1️⃣ Add Razor Pages and Blazor Server
// ================================================================
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// ================================================================
// 2️⃣ Configure EF Core (PostgreSQL)
// ================================================================
builder.Services.AddDbContext<FinancyContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ================================================================
// 3️⃣ Configure ASP.NET Core Identity
// ================================================================
builder.Services.AddDefaultIdentity<User>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<FinancyContext>()
.AddDefaultTokenProviders();

// ================================================================
// 🚀 CRITICAL: Configure OAuth Security for Production
// ================================================================
if (!builder.Environment.IsDevelopment())
{
    builder.Services.Configure<CookiePolicyOptions>(options =>
    {
        options.Secure = CookieSecurePolicy.Always;
    });
    
    builder.Services.ConfigureApplicationCookie(options =>
    {
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    });
}

// ================================================================
// 4️⃣ Configure External Authentication (Google + GitHub)
// ================================================================
builder.Services.AddAuthentication()
    .AddGoogle(options =>
    {
        var cfg = builder.Configuration.GetSection("Authentication:Google");
        options.ClientId = cfg["ClientId"];
        options.ClientSecret = cfg["ClientSecret"];
        options.SaveTokens = true;
        options.CallbackPath = "/signin-google";
    })
    .AddGitHub(options =>
    {
        var cfg = builder.Configuration.GetSection("Authentication:GitHub");
        options.ClientId = cfg["ClientId"];
        options.ClientSecret = cfg["ClientSecret"];
        options.CallbackPath = "/signin-github";
        options.Scope.Add("user:email");
        options.SaveTokens = true;
    });

// ================================================================
// 5️⃣ Register Application Services
// ================================================================
builder.Services.AddScoped<AccountService>();

// ================================================================
// 🚀 RENDER.COM OPTIMIZATION - Memory limits for free tier
// ================================================================
if (!builder.Environment.IsDevelopment())
{
    builder.WebHost.ConfigureKestrel(serverOptions => 
    {
        serverOptions.Limits.MaxRequestBodySize = 10485760; // 10MB
    });
}

var app = builder.Build();

// ================================================================
// 🚀 CRITICAL: Use Forwarded Headers for Production
// ================================================================
app.UseForwardedHeaders();

// ================================================================
// 6️⃣ Configure Middleware Pipeline
// ================================================================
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

// ================================================================
// 7️⃣ Map Endpoints (Razor Pages + Blazor)
// ================================================================
app.MapRazorPages();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

// ================================================================
// 8️⃣ Database Seeding (Initial Categories)
// ================================================================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await SeedData.Initialize(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred seeding the DB.");
    }
}


// ==========================================================
// 🔹 Global Culture Configuration
// Description: Ensures consistent currency, date, and number
//              formatting (always use en-US locale for $ symbol)
// ==========================================================
var defaultCulture = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentCulture = defaultCulture;
CultureInfo.DefaultThreadCurrentUICulture = defaultCulture;


// ================================================================
// 9️⃣ Run Application
// ================================================================
app.Run();