using System.Net;
using AngleSharp.Html.Parser;
using NaPotezu.AdministracijaTestovi.Pomoc;
using NaPotezu.Web.Models;

namespace NaPotezu.AdministracijaTestovi.Integracijski;

public class ModeracijaTokTestovi
{
    [Theory]
    [InlineData(Uloge.Moderator)]
    [InlineData(Uloge.Administrator)]
    public async Task Mjere_UpozorenjePaBlokadaPrekidajuStvarnuPrijavu(string uloga)
    {
        using var app = new TestnaAplikacija();
        using var moderator = await app.Prijavi("ModeratorTest", uloga);
        using var korisnik = await app.Prijavi("CiljTest");
        int id = app.Id("CiljTest");
        string mjera = "/Moderacija/Mjera/" + id;
        var formular = await WebObrazac.Stranica(moderator, mjera);
        Assert.NotNull(formular.QuerySelector("textarea[name='Razlog'][required]"));
        Assert.Equal(2, formular.QuerySelectorAll("select[name='Vrsta'] option").Length);
        var upozorenje = await WebObrazac.Posalji(moderator, mjera, "/Moderacija/Mjera",
            ("KorisnikId", id.ToString()), ("Vrsta", "Upozorenje"), ("Razlog", "Neprimjerena poruka"));
        Assert.Equal(HttpStatusCode.Redirect, upozorenje.StatusCode);
        Assert.False(app.UBazi(db => db.Korisnici.Single(k => k.Id == id).Blokiran));
        var moje = await WebObrazac.Stranica(korisnik, "/Moderacija/MojeMjere");
        Assert.Contains("Neprimjerena poruka", moje.Body!.TextContent);
        Assert.Contains("Upozorenje", moje.Body.TextContent);
        var evidencija = await WebObrazac.Stranica(moderator, "/Moderacija/Evidencija");
        Assert.Contains("CiljTest", evidencija.Body!.TextContent);
        Assert.Contains("ModeratorTest", evidencija.Body.TextContent);
        await WebObrazac.Posalji(moderator, mjera, "/Moderacija/Mjera", ("KorisnikId", id.ToString()),
            ("Vrsta", "Blokada"), ("Razlog", "Ponavljanje ponašanja"));
        Assert.True(app.UBazi(db => db.Korisnici.Single(k => k.Id == id).Blokiran));
        Assert.Equal(2, app.UBazi(db => db.ModeratorskeEvidencije.Count()));
        var prekinuta = await korisnik.GetAsync("/Grupe");
        Assert.Equal(HttpStatusCode.Redirect, prekinuta.StatusCode);
        Assert.Contains("/Account/Login", prekinuta.Headers.Location?.ToString());
        var novaPrijava = await WebObrazac.Posalji(korisnik, "/Account/Login", "/Account/Login",
            ("Email", "ciljtest@test.hr"), ("Password", "Test123!"));
        Assert.Equal(HttpStatusCode.OK, novaPrijava.StatusCode);
        Assert.Contains("Podaci nisu ispravni", new HtmlParser().ParseDocument(await novaPrijava.Content.ReadAsStringAsync()).Body!.TextContent);
        var popis = await WebObrazac.Stranica(moderator, "/Moderacija");
        Assert.Contains("Blokiran", popis.Body!.TextContent);
    }

    [Theory]
    [InlineData("", "Upozorenje")]
    [InlineData("Razlog", "99")]
    public async Task Mjera_NeispravanObrazacNeSpremaEvidenciju(string razlog, string vrsta)
    {
        using var app = new TestnaAplikacija();
        using var moderator = await app.Prijavi("ModeratorTest", Uloge.Moderator);
        using var korisnik = await app.Prijavi("CiljTest");
        int id = app.Id("CiljTest");
        var odgovor = await WebObrazac.Posalji(moderator, "/Moderacija/Mjera/" + id,
            "/Moderacija/Mjera", ("KorisnikId", id.ToString()), ("Vrsta", vrsta), ("Razlog", razlog));
        Assert.Equal(HttpStatusCode.OK, odgovor.StatusCode);
        Assert.Equal(0, app.UBazi(db => db.ModeratorskeEvidencije.Count()));
        Assert.Contains("validation-summary-errors", await odgovor.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.NotFound, (await moderator.GetAsync("/Moderacija/Mjera/999999")).StatusCode);
    }
}
