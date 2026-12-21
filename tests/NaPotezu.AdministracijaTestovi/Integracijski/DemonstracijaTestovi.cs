using System.Net;
using NaPotezu.AdministracijaTestovi.Pomoc;
using NaPotezu.Web.Models;

namespace NaPotezu.AdministracijaTestovi.Integracijski;

// Kraći primjer za obranu: stvarni HTTP, kontroler, fasada, servisi, SQLite i Razor.
public class DemonstracijaTestovi
{
    [Fact]
    public async Task Pozivnica_PrihvacanjemNastajeClanstvo()
    {
        using var app = new TestnaAplikacija();
        using var vlasnik = await app.Prijavi("VlasnikTest");
        using var primatelj = await app.Prijavi("PrimateljTest");
        await WebObrazac.Posalji(vlasnik, "/Grupe/Create", "/Grupe/Create", ("Naziv", "Grupa za obranu"));
        int grupaId = app.UBazi(db => db.Grupe.Single().Id);
        await WebObrazac.Posalji(vlasnik, "/Grupe/Details/" + grupaId, "/Grupe/Pozovi",
            ("GrupaId", grupaId.ToString()), ("Email", "primateljtest@test.hr"));
        int pozivId = app.UBazi(db => db.Pozivnice.Single().Id);
        var odgovor = await WebObrazac.Posalji(primatelj, "/Grupe", "/Grupe/Odgovori",
            ("id", pozivId.ToString()), ("prihvati", "true"));
        Assert.Equal(HttpStatusCode.Redirect, odgovor.StatusCode);
        Assert.Equal(StatusPozivnice.Prihvacena, app.UBazi(db => db.Pozivnice.Single().Status));
        Assert.Equal(2, app.UBazi(db => db.ClanoviGrupa.Count(c => c.GrupaId == grupaId)));
        var stranica = await WebObrazac.Stranica(primatelj, "/Grupe/Details/" + grupaId);
        Assert.Contains("Grupa za obranu", stranica.QuerySelector("h1")!.TextContent);
        Assert.Contains("Član grupe", stranica.Body!.TextContent);
    }
}
