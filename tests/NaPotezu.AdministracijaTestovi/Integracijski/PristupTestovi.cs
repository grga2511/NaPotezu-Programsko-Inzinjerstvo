using System.Net;
using Microsoft.EntityFrameworkCore;
using NaPotezu.AdministracijaTestovi.Pomoc;
using NaPotezu.Web.Models;

namespace NaPotezu.AdministracijaTestovi.Integracijski;

public class PristupTestovi
{
    [Fact]
    public async Task Pocetak_StvarneMigracijeIStraniceRadeNaOdvojenojBazi()
    {
        using var app = new TestnaAplikacija();
        using var client = await app.Prijavi();
        Assert.Equal(6, app.UBazi(db => db.Database.GetAppliedMigrations().Count()));
        foreach (string putanja in new[] { "/Predmeti", "/Predmeti/Create", "/Grupe", "/Grupe/Create", "/Moderacija/MojeMjere" })
        {
            var html = await WebObrazac.Stranica(client, putanja);
            Assert.NotNull(html.QuerySelector("h1"));
        }
    }

    [Theory]
    [InlineData("/Administracija")]
    [InlineData("/Moderacija")]
    [InlineData("/Grupe")]
    [InlineData("/Predmeti")]
    public async Task AnonimniKorisnik_UsmjeravaSeNaPrijavu(string putanja)
    {
        using var app = new TestnaAplikacija();
        using var client = app.CreateClient(new() { AllowAutoRedirect = false });
        var odgovor = await client.GetAsync(putanja);
        Assert.Equal(HttpStatusCode.Redirect, odgovor.StatusCode);
        Assert.Contains("/Account/Login", odgovor.Headers.Location?.ToString());
    }

    [Theory]
    [InlineData(Uloge.Korisnik, "/Administracija")]
    [InlineData(Uloge.Moderator, "/Administracija")]
    [InlineData(Uloge.Korisnik, "/Moderacija")]
    public async Task Uloga_OdbijaNeovlasteniPristup(string uloga, string putanja)
    {
        using var app = new TestnaAplikacija();
        using var client = await app.Prijavi("TestAna", uloga);
        WebObrazac.Zabrana(await client.GetAsync(putanja));
    }

    [Fact]
    public async Task Profil_GumbiZaUlogeStalnoPostojeIOsvjezavajuOvlasti()
    {
        using var app = new TestnaAplikacija();
        using var client = await app.Prijavi();
        var profil = await WebObrazac.Stranica(client, "/Profile");
        var gumbi = profil.QuerySelectorAll("button[name='uloga']").Select(b => b.GetAttribute("value"));
        Assert.Contains(Uloge.Administrator, gumbi); Assert.Contains(Uloge.Moderator, gumbi);
        Assert.Contains(Uloge.Korisnik, gumbi);
        await WebObrazac.Posalji(client, "/Profile", "/Uloge/Promijeni", ("uloga", Uloge.Administrator));
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Administracija")).StatusCode);
        await WebObrazac.Posalji(client, "/Profile", "/Uloge/Promijeni", ("uloga", Uloge.Korisnik));
        WebObrazac.Zabrana(await client.GetAsync("/Administracija"));
        var losa = await WebObrazac.Posalji(client, "/Profile", "/Uloge/Promijeni", ("uloga", "Superadmin"));
        Assert.Equal(HttpStatusCode.BadRequest, losa.StatusCode);
        Assert.Equal(Uloge.Korisnik, app.UBazi(db => db.Korisnici.Single(k => k.Ime == "TestAna").Uloga));
    }

    [Fact]
    public async Task PostZahtjevi_BezAntiforgeryTokenaSeOdbijaju()
    {
        using var app = new TestnaAplikacija();
        using var client = await app.Prijavi("AdminTest", Uloge.Administrator);
        foreach (string putanja in new[] { "/Predmeti/Create", "/Predmeti/Spremi", "/Grupe/Create",
            "/Grupe/Pozovi", "/Grupe/Odgovori", "/Moderacija/Mjera", "/Administracija/Obrisi/1", "/Uloge/Promijeni" })
        {
            var odgovor = await client.PostAsync(putanja, new FormUrlEncodedContent(new Dictionary<string, string>()));
            Assert.Equal(HttpStatusCode.BadRequest, odgovor.StatusCode);
        }
    }
}
