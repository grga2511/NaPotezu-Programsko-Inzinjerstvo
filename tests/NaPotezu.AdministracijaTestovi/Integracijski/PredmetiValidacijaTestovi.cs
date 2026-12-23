using System.Net;
using AngleSharp.Html.Parser;
using NaPotezu.AdministracijaTestovi.Pomoc;
using NaPotezu.Web.Models;

namespace NaPotezu.AdministracijaTestovi.Integracijski;

public class PredmetiValidacijaTestovi
{
    [Theory]
    [InlineData("prazno")]
    [InlineData("vrsta")]
    [InlineData("sam-sebe")]
    [InlineData("nedostaje")]
    public async Task Create_NeispravanObrazacPrikazujeGreskuINeSprema(string slucaj)
    {
        using var app = new TestnaAplikacija();
        using var client = await app.Prijavi();
        var odgovor = await WebObrazac.Posalji(client, "/Predmeti/Create", "/Predmeti/Create",
            ("Naslov", slucaj == "prazno" ? "" : "Naslov"), ("Opis", "Opis"),
            ("Vrsta", slucaj == "vrsta" ? "99" : "Prijava"),
            ("PrijavljeniKorisnikId", slucaj == "sam-sebe" ? app.Id("TestAna").ToString() : "999999"));
        Assert.Equal(HttpStatusCode.OK, odgovor.StatusCode);
        var html = new HtmlParser().ParseDocument(await odgovor.Content.ReadAsStringAsync());
        Assert.NotNull(html.QuerySelector(".validation-summary-errors"));
        Assert.Equal(0, app.UBazi(db => db.Predmeti.Count()));
    }

    [Fact]
    public async Task Prijava_SpremaCiljAObraduSmijeRaditiSamoAdministrator()
    {
        using var app = new TestnaAplikacija();
        using var autor = await app.Prijavi("AutorTest");
        using var cilj = await app.Prijavi("CiljTest");
        using var admin = await app.Prijavi("AdminTest", Uloge.Administrator);
        await WebObrazac.Posalji(autor, "/Predmeti/Create", "/Predmeti/Create",
            ("Naslov", "Prijava ponašanja"), ("Opis", "Opis ponašanja"),
            ("Vrsta", "Prijava"), ("PrijavljeniKorisnikId", app.Id("CiljTest").ToString()));
        int id = app.UBazi(db => db.Predmeti.Single().Id);
        Assert.Equal(app.Id("CiljTest"), app.UBazi(db => db.Predmeti.Single().PrijavljeniKorisnikId));
        var zabrana = await WebObrazac.Posalji(autor, "/Predmeti/Details/" + id, "/Predmeti/Spremi",
            ("Obrada.Id", id.ToString()), ("Obrada.Status", "Rijeseno"));
        WebObrazac.Zabrana(zabrana);
        await WebObrazac.Posalji(admin, "/Predmeti/Details/" + id, "/Predmeti/Spremi",
            ("Obrada.Id", id.ToString()), ("Obrada.Status", "UObradi"));
        var greska = await WebObrazac.Stranica(admin, "/Predmeti/Details/" + id);
        Assert.Contains("Dodijeli predmet", greska.Body!.TextContent);
        Assert.Equal(StatusPredmeta.Novo, app.UBazi(db => db.Predmeti.Single().Status));
    }
}
