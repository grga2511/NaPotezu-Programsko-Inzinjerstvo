using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NaPotezu.Web.Controllers;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;

namespace NaPotezu.DogadajiTestovi.Pomoc;

public class TestnaAplikacija : WebApplicationFactory<EventsController>
{
    private readonly string _mapa = Path.Combine(Path.GetTempPath(), "napotezu-dogadaji-" + Guid.NewGuid());

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        Directory.CreateDirectory(_mapa);
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:Default", "Data Source=" + Path.Combine(_mapa, "test.db"));
    }

    public T UBazi<T>(Func<NaPotezuDbContext, T> radnja)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<NaPotezuDbContext>();
        Assert.StartsWith(_mapa, db.Database.GetDbConnection().DataSource);
        return radnja(db);
    }

    public async Task<T> UBaziAsync<T>(Func<NaPotezuDbContext, Task<T>> radnja)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<NaPotezuDbContext>();
        Assert.StartsWith(_mapa, db.Database.GetDbConnection().DataSource);
        return await radnja(db);
    }

    public int Id(string ime) => UBazi(db => db.Korisnici.Single(k => k.Ime == ime).Id);

    public Dogadaj DohvatiDogadaj(int id) => UBazi(db => db.Dogadaji.AsNoTracking().Single(d => d.Id == id));

    public StatusSudionika? StatusIgraca(int dogadajId, string ime)
    {
        int korisnikId = Id(ime);
        return UBazi(db => db.SudioniciDogadaja
            .Where(s => s.DogadajId == dogadajId && s.KorisnikId == korisnikId)
            .Select(s => (StatusSudionika?)s.Status)
            .SingleOrDefault());
    }

    public void DodajKorisnika(string ime)
    {
        UBazi(db =>
        {
            db.Korisnici.Add(new Korisnik { Ime = ime, Email = ime.ToLowerInvariant() + "@test.hr", Lozinka = "Test123!" });
            return db.SaveChanges();
        });
    }

    public HttpClient NoviKlijent()
    {
        return CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true,
            BaseAddress = new Uri("http://localhost")
        });
    }

    public async Task<HttpClient> Prijavi(string ime, bool novi = true)
    {
        if (novi)
        {
            DodajKorisnika(ime);
        }

        var client = NoviKlijent();
        var prijava = await WebObrazac.Posalji(client, "/Account/Login", "/Account/Login",
            ("Email", ime.ToLowerInvariant() + "@test.hr"), ("Password", "Test123!"));
        Assert.Equal(HttpStatusCode.Redirect, prijava.StatusCode);
        return client;
    }

    public async Task<int> StvoriDogadaj(HttpClient organizator, string naziv, int maxIgraca = 4)
    {
        var odgovor = await WebObrazac.Posalji(organizator, "/Events/Create", "/Events/Create",
            ("Naziv", naziv), ("Igra", "Catan"), ("Lokacija", "Igraonica"),
            ("Termin", "2027-03-10T18:00"), ("MaxIgraca", maxIgraca.ToString()), ("Opis", ""));
        Assert.Equal(HttpStatusCode.Redirect, odgovor.StatusCode);
        return UBazi(db => db.Dogadaji.Single(d => d.Naziv == naziv).Id);
    }

    public void UGrupi(params string[] imena)
    {
        UBazi(db =>
        {
            var grupa = new Grupa { Naziv = "Grupa " + Guid.NewGuid().ToString("N")[..6], AdministratorId = db.Korisnici.Single(k => k.Ime == imena[0]).Id };
            db.Grupe.Add(grupa);
            db.SaveChanges();
            foreach (var ime in imena)
            {
                db.ClanoviGrupa.Add(new ClanGrupe { GrupaId = grupa.Id, KorisnikId = db.Korisnici.Single(k => k.Ime == ime).Id });
            }

            return db.SaveChanges();
        });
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
