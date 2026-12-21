using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using NorthwindWeb.Data;
using NorthwindWeb.Security;
using NorthwindWeb.Services;

var builder = WebApplication.CreateBuilder(args);

// Base de datos Northwind (módulos CRUD)
builder.Services.AddDbContext<NorthwindContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("NorthwindConnection")));

// Base de datos de Identity (usuarios, roles y relaciones)
builder.Services.AddDbContext<ApplicationIdentityContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("NorthwindIdentity")));

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationIdentityContext>();

// Cada minuto se revalida la cookie contra la base de datos.
// Así un cambio de rol o de SecurityStamp se refleja sin esperar a que expire la sesión.
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.FromMinutes(1);
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    options.SlidingExpiration = true;
});

// Google solo se registra si las credenciales existen (evita errores en IIS)
var googleId = builder.Configuration["Authentication:Google:ClientId"];
var googleSecret = builder.Configuration["Authentication:Google:ClientSecret"];
if (!string.IsNullOrWhiteSpace(googleId) && !string.IsNullOrWhiteSpace(googleSecret))
{
    builder.Services.AddAuthentication()
        .AddGoogle(options =>
        {
            options.ClientId = googleId;
            options.ClientSecret = googleSecret;
        });
}

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Servicio de correo electrónico
builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();

// Notificación automática de existencias bajas (plantilla HTML + SMTP)
builder.Services.AddScoped<StockNotificationService>();

var app = builder.Build();

// Crea los 4 roles y, en desarrollo, los usuarios de prueba
await IdentitySeed.RunAsync(app.Services, app.Configuration, app.Environment);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages(); // Páginas de Identity: login, registro, logout, etc.

app.Run();
