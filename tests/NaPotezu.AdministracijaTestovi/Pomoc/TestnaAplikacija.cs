using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;

namespace NaPotezu.AdministracijaTestovi.Pomoc;

// Stvarna aplikacija i SQLite, bez zamjene autentifikacije, servisa ili spremišta mockovima.
public class TestnaAplikacija : WebApplicationFactory<Program>
{
    private readonly string _mapa = Path.Combine(Path.GetTempPath(), "napotezu-test-" + Guid.NewGuid());

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        Directory.CreateDirectory(_mapa);
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:Default", "Data Source=" + Path.Combine(_mapa, "test.db"));
    }

    public T UBazi<T>(Func<NaPotezuDbContext, T> radnja)
    {
        using var scope = Services.CreateScope();
        return radnja(scope.ServiceProvider.GetRequiredService<NaPotezuDbContext>());
    }

    public int Id(string ime) => UBazi(db => db.Korisnici.Single(k => k.Ime == ime).Id);

    public async Task<HttpClient> Prijavi(string ime = "TestAna", string uloga = Uloge.Korisnik)
    {
        var client = CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false, HandleCookies = true, BaseAddress = new Uri("http://localhost")
        });
        UBazi(db =>
        {
            // Provjera sprečava da test ikada radi s bazom postojećeg projekta.
            Assert.StartsWith(_mapa, db.Database.GetDbConnection().DataSource);
            db.Korisnici.Add(new Korisnik { Ime = ime, Email = ime.ToLowerInvariant() + "@test.hr", Lozinka = "Test123!" });
            return db.SaveChanges();
        });
        var prijava = await WebObrazac.Posalji(client, "/Account/Login", "/Account/Login",
            ("Email", ime.ToLowerInvariant() + "@test.hr"), ("Password", "Test123!"));
        Assert.Equal(HttpStatusCode.Redirect, prijava.StatusCode);
        if (uloga != Uloge.Korisnik)
        {
            var promjena = await WebObrazac.Posalji(client, "/Profile", "/Uloge/Promijeni", ("uloga", uloga));
            Assert.Equal(HttpStatusCode.Redirect, promjena.StatusCode);
        }
        return client;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing && Directory.Exists(_mapa))
        {
            SqliteConnection.ClearAllPools();
            Directory.Delete(_mapa, true);
        }
    }
}
