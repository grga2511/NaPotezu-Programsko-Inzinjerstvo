using NaPotezu.Web.Services.Moderacija;
using NaPotezu.Web.Services.Grupe;
using NaPotezu.Web.Services.Predmeti;
using NaPotezu.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
NaPotezu.Web.Services.RegistracijaRacuna.Dodaj(builder.Services);
builder.Services.AddScoped<AdministratorskoBrisanjeService>();
builder.Services.AddScoped<ModeracijaService>();
builder.Services.AddScoped<GrupeService>();
builder.Services.AddScoped<PozivniceService>();
builder.Services.AddScoped<GrupaFacade>();
builder.Services.AddScoped<ObradaPredmetaService>();

builder.Services.AddMemoryCache();
builder.Services.AddScoped<NaPotezu.Web.Security.ProvjeraPrijave>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.Name = "NaPotezu.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.EventsType = typeof(NaPotezu.Web.Security.ProvjeraPrijave);
        options.Cookie.Name = "NaPotezu.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
    });
builder.Services.AddAuthorization();

// Postojeću bazu uvijek tražimo u mapi web projekta.
string putanjaBaze = Path.Combine(builder.Environment.ContentRootPath, "napotezu.db");
string vezaBaze = builder.Configuration.GetConnectionString("Default")
    ?? "Data Source=" + putanjaBaze;
builder.Services.AddDbContext<NaPotezuDbContext>(options => options.UseSqlite(vezaBaze));
NaPotezu.Web.Services.UpravljanjeDogadajima.RegistracijaDogadaja.Dodaj(builder.Services);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NaPotezuDbContext>();
    UskladivanjeMigracija.Pokreni(db);
    bool novaBaza = !db.Database.GetAppliedMigrations().Any();
    db.Database.Migrate();
    PocetniPodaci.Napuni(db, novaBaza);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Events}/{action=Index}/{id?}");
app.Run();

// Omogućuje integracijskim testovima pristup pokretanju aplikacije.
public partial class Program { }
