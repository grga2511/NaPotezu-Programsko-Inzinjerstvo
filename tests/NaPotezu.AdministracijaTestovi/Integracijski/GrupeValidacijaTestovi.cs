using System.Net;
using AngleSharp.Html.Parser;
using NaPotezu.AdministracijaTestovi.Pomoc;

namespace NaPotezu.AdministracijaTestovi.Integracijski;

public class GrupeValidacijaTestovi
{
    [Fact]
    public async Task Obrazac_ProvjeravaUnosIPrikazujeTekstBezIzvrsavanjaHTMLa()
    {
        using var app = new TestnaAplikacija();
        using var client = await app.Prijavi();
        var pogresan = await WebObrazac.Posalji(client, "/Grupe/Create", "/Grupe/Create", ("Naziv", ""));
        Assert.Equal(HttpStatusCode.OK, pogresan.StatusCode);
        Assert.Equal(0, app.UBazi(db => db.Grupe.Count()));
        Assert.Contains("validation-summary-errors", await pogresan.Content.ReadAsStringAsync());
        await WebObrazac.Posalji(client, "/Grupe/Create", "/Grupe/Create",
            ("Naziv", "Moja grupa"), ("Opis", "<script id='pokusaj'>alert(1)</script>"));
        int id = app.UBazi(db => db.Grupe.Single().Id);
        string detalji = "/Grupe/Details/" + id;
        var prikaz = await WebObrazac.Stranica(client, detalji);
        Assert.Null(prikaz.QuerySelector("script#pokusaj"));
        Assert.Contains("<script", prikaz.Body!.TextContent);
        string edit = "/Grupe/Edit/" + id;
        var izmjena = await WebObrazac.Posalji(client, edit, edit, ("Naziv", ""));
        Assert.Equal(HttpStatusCode.OK, izmjena.StatusCode);
        Assert.Equal("Moja grupa", app.UBazi(db => db.Grupe.Single().Naziv));
        var email = await WebObrazac.Posalji(client, detalji, "/Grupe/Pozovi",
            ("GrupaId", id.ToString()), ("Email", "krivi-email"));
        Assert.Equal(HttpStatusCode.Redirect, email.StatusCode);
        Assert.Contains("ispravnu e-mail", (await WebObrazac.Stranica(client, detalji)).Body!.TextContent);
        Assert.Equal(0, app.UBazi(db => db.Pozivnice.Count()));
        // Rezultat ponovnog prikaza ostaje valjan HTML i zadržava obrazac za poziv.
        var html = new HtmlParser().ParseDocument(await (await client.GetAsync(detalji)).Content.ReadAsStringAsync());
        Assert.NotNull(html.QuerySelector("form[action='/Grupe/Pozovi']"));
    }
}
