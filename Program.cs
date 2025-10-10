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

var builder = WebApplication.CreateBuilder(args);

// ================================================================
// 🚀 RENDER.COM COMPATIBILITY - Added for deployment
// ================================================================
builder.WebHost.UseUrls("http://0.0.0.0:10000");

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
        
        // 🚀 OAuth Callback URL configuration for production
        if (!builder.Environment.IsDevelopment())
        {
            var baseUrl = builder.Configuration["Application:BaseUrl"];
            if (!string.IsNullOrEmpty(baseUrl))
            {
                options.AuthorizationEndpoint += $"?redirect_uri={Uri.EscapeDataString($"{baseUrl}/signin-google")}";
            }
        }
    })
    .AddGitHub(options =>
    {
        var cfg = builder.Configuration.GetSection("Authentication:GitHub");
        options.ClientId = cfg["ClientId"];
        options.ClientSecret = cfg["ClientSecret"];
        options.CallbackPath = "/signin-github";
        options.Scope.Add("user:email");
        options.SaveTokens = true;
        
        // 🚀 OAuth Callback URL configuration for production
        if (!builder.Environment.IsDevelopment())
        {
            var baseUrl = builder.Configuration["Application:BaseUrl"];
            if (!string.IsNullOrEmpty(baseUrl))
            {
                options.AuthorizationEndpoint += $"?redirect_uri={Uri.EscapeDataString($"{baseUrl}/signin-github")}";
            }
        }
    });

// ================================================================
// 5️⃣ Register Application Services
// ================================================================
builder.Services.AddScoped<AccountService>();

// ================================================================
// 🚀 RENDER.COM OPTIMIZATION - Memory limits for free tier
// ================================================================
builder.WebHost.ConfigureKestrel(serverOptions => 
{
    serverOptions.Limits.MaxRequestBodySize = 10485760; // 10MB
});

var app = builder.Build();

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

// ================================================================
// 9️⃣ Run Application
// ================================================================
app.Run();