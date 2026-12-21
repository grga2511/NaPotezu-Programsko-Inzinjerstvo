using System.Net;
using NaPotezu.AdministracijaTestovi.Pomoc;
using NaPotezu.Web.Models;

namespace NaPotezu.AdministracijaTestovi.Integracijski;

public class GrupeTokTestovi
{
    [Fact]
    public async Task Grupa_StvaranjeUredivanjePozivanjeIPridruzivanje()
    {
        using var app = new TestnaAplikacija();
        using var vlasnik = await app.Prijavi("VlasnikTest");
        using var clan = await app.Prijavi("ClanTest");
        using var stranac = await app.Prijavi("StranacTest");
        var pocetak = await WebObrazac.Stranica(vlasnik, "/Grupe");
        Assert.NotNull(pocetak.QuerySelector(".empty"));
        var stvaranje = await WebObrazac.Posalji(vlasnik, "/Grupe/Create", "/Grupe/Create",
            ("Naziv", " Večernji igrači "), ("Opis", " Prva grupa "));
        Assert.Equal(HttpStatusCode.Redirect, stvaranje.StatusCode);
        var grupa = app.UBazi(db => db.Grupe.Single());
        Assert.Equal("Večernji igrači", grupa.Naziv);
        Assert.Equal(app.Id("VlasnikTest"), grupa.AdministratorId);
        Assert.Equal(1, app.UBazi(db => db.ClanoviGrupa.Count(c => c.GrupaId == grupa.Id)));
        string detalji = "/Grupe/Details/" + grupa.Id;
        string uredi = "/Grupe/Edit/" + grupa.Id;
        var pocetniDetalji = await WebObrazac.Stranica(vlasnik, detalji);
        Assert.NotNull(pocetniDetalji.QuerySelector("form[action='/Grupe/Pozovi']"));
        Assert.Contains("Nema neodgovorenih pozivnica", pocetniDetalji.Body!.TextContent);
        await WebObrazac.Posalji(vlasnik, uredi, uredi, ("Naziv", "Nova grupa"), ("Opis", "Novi opis"));
        Assert.Equal("Nova grupa", app.UBazi(db => db.Grupe.Single().Naziv));
        WebObrazac.Zabrana(await stranac.GetAsync(detalji));
        WebObrazac.Zabrana(await stranac.GetAsync(uredi));
        await WebObrazac.Posalji(vlasnik, detalji, "/Grupe/Pozovi",
            ("GrupaId", grupa.Id.ToString()), ("Email", "clantest@test.hr"));
        int pozivId = app.UBazi(db => db.Pozivnice.Single().Id);
        Assert.Contains("ClanTest", (await WebObrazac.Stranica(vlasnik, detalji)).Body!.TextContent);
        var poziv = await WebObrazac.Stranica(clan, "/Grupe");
        Assert.NotNull(poziv.QuerySelector("button[name='prihvati'][value='true']"));
        Assert.NotNull(poziv.QuerySelector("button[name='prihvati'][value='false']"));
        await WebObrazac.Posalji(vlasnik, detalji, "/Grupe/Pozovi",
            ("GrupaId", grupa.Id.ToString()), ("Email", "clantest@test.hr"));
        Assert.Equal(1, app.UBazi(db => db.Pozivnice.Count()));
        Assert.Contains("već čeka odgovor", (await WebObrazac.Stranica(vlasnik, detalji)).Body!.TextContent);
        await WebObrazac.Posalji(clan, "/Grupe", "/Grupe/Odgovori", ("id", pozivId.ToString()), ("prihvati", "true"));
        Assert.Equal(StatusPozivnice.Prihvacena, app.UBazi(db => db.Pozivnice.Single().Status));
        Assert.Equal(2, app.UBazi(db => db.ClanoviGrupa.Count()));
        var prikazClana = await WebObrazac.Stranica(clan, detalji);
        Assert.Contains("Član grupe", prikazClana.Body!.TextContent);
        Assert.Null(prikazClana.QuerySelector("form[action='/Grupe/Pozovi']"));
        Assert.Null(prikazClana.QuerySelector("a[href='/Grupe/Edit/" + grupa.Id + "']"));
        Assert.Contains("Nova grupa", (await WebObrazac.Stranica(clan, "/Grupe")).Body!.TextContent);
        var tudaIzmjena = await WebObrazac.Posalji(clan, "/Grupe", uredi, ("Naziv", "Tuđa izmjena"));
        WebObrazac.Zabrana(tudaIzmjena);
        Assert.Equal("Nova grupa", app.UBazi(db => db.Grupe.Single().Naziv));
    }

    [Fact]
    public async Task Pozivnica_OdbijanjePonovniPozivIZastitaTudegOdgovora()
    {
        using var app = new TestnaAplikacija();
        using var vlasnik = await app.Prijavi("VlasnikTest");
        using var clan = await app.Prijavi("ClanTest");
        await WebObrazac.Posalji(vlasnik, "/Grupe/Create", "/Grupe/Create", ("Naziv", "Grupa"));
        int grupaId = app.UBazi(db => db.Grupe.Single().Id);
        string detalji = "/Grupe/Details/" + grupaId;
        await WebObrazac.Posalji(vlasnik, detalji, "/Grupe/Pozovi", ("GrupaId", grupaId.ToString()), ("Email", "clantest@test.hr"));
        int id = app.UBazi(db => db.Pozivnice.Single().Id);
        await WebObrazac.Posalji(vlasnik, "/Grupe", "/Grupe/Odgovori", ("id", id.ToString()), ("prihvati", "true"));
        Assert.Equal(StatusPozivnice.NaCekanju, app.UBazi(db => db.Pozivnice.Single().Status));
        await WebObrazac.Posalji(clan, "/Grupe", "/Grupe/Odgovori", ("id", id.ToString()), ("prihvati", "false"));
        Assert.Equal(StatusPozivnice.Odbijena, app.UBazi(db => db.Pozivnice.Single().Status));
        Assert.Equal(1, app.UBazi(db => db.ClanoviGrupa.Count()));
        Assert.Contains("Pozivnica je odbijena", (await WebObrazac.Stranica(clan, "/Grupe")).Body!.TextContent);
        await WebObrazac.Posalji(vlasnik, detalji, "/Grupe/Pozovi", ("GrupaId", grupaId.ToString()), ("Email", "clantest@test.hr"));
        Assert.Equal(id, app.UBazi(db => db.Pozivnice.Single().Id));
        Assert.Equal(StatusPozivnice.NaCekanju, app.UBazi(db => db.Pozivnice.Single().Status));
    }
}
