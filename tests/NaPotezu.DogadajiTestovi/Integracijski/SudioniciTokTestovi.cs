using NaPotezu.DogadajiTestovi.Pomoc;
using NaPotezu.Web.Models;

namespace NaPotezu.DogadajiTestovi.Integracijski;

public class SudioniciTokTestovi
{
    [Fact]
    public async Task Pozivnice_PrijateljIPretragaPrihvacanjeOdbijanjeIUklanjanje()
    {
        using var app = new TestnaAplikacija();
        using var organizator = await app.Prijavi("OrganizatorTest");
        using var prijatelj = await app.Prijavi("PrijateljTest");
        using var iva = await app.Prijavi("IvaTest");
        app.UGrupi("OrganizatorTest", "PrijateljTest");
        int id = await app.StvoriDogadaj(organizator, "Večer Dixita", 3);
        string detalji = "/Events/Details/" + id;

        var pocetak = await WebObrazac.Stranica(organizator, detalji);
        Assert.Equal(new[] { "PrijateljTest" }, pocetak.QuerySelectorAll("#prijatelj option").Select(o => o.TextContent));
        Assert.Equal("Nema pozivnica koje čekaju odgovor.", WebObrazac.Tekst(pocetak, "#participants p.muted:nth-of-type(2)"));

        var prekratko = await WebObrazac.Stranica(organizator, detalji + "?pretraga=i");
        Assert.Equal("Za pretragu unesi barem 2 znaka imena ili e-mail adrese.", WebObrazac.Tekst(prekratko, "#invite-players p.error"));
        var nista = await WebObrazac.Stranica(organizator, detalji + "?pretraga=nepostojeci");
        Assert.Equal("Nema igrača koji odgovaraju upitu.", WebObrazac.Tekst(nista, "#invite-players p.muted"));
        var pretraga = await WebObrazac.Stranica(organizator, detalji + "?pretraga=IVATEST");
        Assert.Equal("IvaTest Pozovi Blokiraj", WebObrazac.Tekst(pretraga, ".search-result"));

        int prijateljId = app.Id("PrijateljTest");
        int ivaId = app.Id("IvaTest");
        Assert.Equal("Pozivnica je poslana.", WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Pozovi", ("korisnikId", prijateljId.ToString()))));
        Assert.Equal("Pozivnica je poslana.", WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Pozovi", ("korisnikId", ivaId.ToString()))));
        Assert.Equal("Pozivnica tom igraču već čeka odgovor.", WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Pozovi", ("korisnikId", ivaId.ToString()))));
        Assert.Equal("Organizator je već na događaju.", WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Pozovi", ("korisnikId", app.Id("OrganizatorTest").ToString()))));
        Assert.Equal("Igrač nije pronađen ili je blokiran.", WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Pozovi", ("korisnikId", "9999"))));
        Assert.Equal("Samo organizator može upravljati sudionicima.", WebObrazac.Poruka(await WebObrazac.Radnja(prijatelj, id, "Pozovi", ("korisnikId", ivaId.ToString()))));

        var poslano = await WebObrazac.Stranica(organizator, detalji + "?pretraga=ivatest");
        Assert.Empty(poslano.QuerySelectorAll("#prijatelj option"));
        Assert.Equal("IvaTest Pozvan Blokiraj", WebObrazac.Tekst(poslano, ".search-result"));
        Assert.Equal(2, poslano.QuerySelectorAll($"form[action='/Events/Ukloni/{id}'] button").Count(b => b.TextContent == "Povuci pozivnicu"));

        var popis = await WebObrazac.Stranica(iva, "/Events");
        Assert.Contains("Večer Dixita", WebObrazac.Tekst(popis, "#event-invitations"));
        var pozvana = await WebObrazac.Stranica(iva, detalji);
        Assert.Equal("Organizator te pozvao na ovaj događaj.", WebObrazac.Tekst(pozvana, "#participation-status"));

        var prihvaceno = await WebObrazac.Radnja(iva, id, "OdgovoriNaPozivnicu", ("prihvati", "true"));
        Assert.Equal("Prihvatio si pozivnicu i prijavljen si na događaj.", WebObrazac.Poruka(prihvaceno));
        Assert.Equal("2 / 3", WebObrazac.BrojIgraca(prihvaceno));
        Assert.Equal(StatusSudionika.Prijavljen, app.StatusIgraca(id, "IvaTest"));
        Assert.Equal("Pozivnica nije pronađena ili je već odgovorena.",
            WebObrazac.Poruka(await WebObrazac.Radnja(iva, id, "OdgovoriNaPozivnicu", ("prihvati", "true"))));

        var odbijeno = await WebObrazac.Radnja(prijatelj, id, "OdgovoriNaPozivnicu", ("prihvati", "false"));
        Assert.Equal("Pozivnica je odbijena.", WebObrazac.Poruka(odbijeno));
        Assert.Null(app.StatusIgraca(id, "PrijateljTest"));

        var uklonjena = await WebObrazac.Radnja(organizator, id, "Ukloni", ("korisnikId", ivaId.ToString()));
        Assert.Equal("Igrač je uklonjen s događaja.", WebObrazac.Poruka(uklonjena));
        Assert.Equal("1 / 3", WebObrazac.BrojIgraca(uklonjena));
        Assert.Equal(StatusSudionika.Uklonjen, app.StatusIgraca(id, "IvaTest"));
        Assert.Equal("Igrač nije na popisu ovog događaja.", WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Ukloni", ("korisnikId", ivaId.ToString()))));

        var ivinPogled = await WebObrazac.Stranica(iva, detalji);
        Assert.Equal("Organizator te uklonio s ovog događaja.", WebObrazac.Tekst(ivinPogled, "#participation-status"));
        var ponovnaPrijava = await WebObrazac.Radnja(iva, id, "Join");
        Assert.Equal("Organizator te uklonio s ovog događaja.", WebObrazac.Poruka(ponovnaPrijava));
        Assert.Equal("1 / 3", WebObrazac.BrojIgraca(ponovnaPrijava));

        Assert.Equal("Pozivnica je poslana.", WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Pozovi", ("korisnikId", ivaId.ToString()))));
        Assert.Equal(StatusSudionika.Pozvan, app.StatusIgraca(id, "IvaTest"));
        Assert.Equal("Igrač je uklonjen s događaja.", WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Ukloni", ("korisnikId", ivaId.ToString()))));
        Assert.Null(app.StatusIgraca(id, "IvaTest"));
    }

    [Fact]
    public async Task Blokiranje_OslobadaMjestoIBrineDaSeIgracNeMozeVratiti()
    {
        using var app = new TestnaAplikacija();
        using var organizator = await app.Prijavi("OrganizatorTest");
        using var marko = await app.Prijavi("MarkoTest");
        using var luka = await app.Prijavi("LukaTest");
        int id = await app.StvoriDogadaj(organizator, "Turnir u šahu", 2);
        int markoId = app.Id("MarkoTest");
        int lukaId = app.Id("LukaTest");

        Assert.Equal("2 / 2", WebObrazac.BrojIgraca(await WebObrazac.Radnja(marko, id, "Join")));
        Assert.Equal("Događaj je popunjen, pa ne možeš pozivati nove igrače.",
            WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Pozovi", ("korisnikId", lukaId.ToString()))));

        var blokiran = await WebObrazac.Radnja(organizator, id, "Blokiraj", ("korisnikId", markoId.ToString()));
        Assert.Equal("Igraču je zabranjeno sudjelovanje na ovom događaju.", WebObrazac.Poruka(blokiran));
        Assert.Equal("1 / 2", WebObrazac.BrojIgraca(blokiran));
        Assert.Contains("MarkoTest Odblokiraj", WebObrazac.Tekst(blokiran, "#participants"));
        Assert.Equal(StatusSudionika.Blokiran, app.StatusIgraca(id, "MarkoTest"));

        var markovPogled = await WebObrazac.Stranica(marko, "/Events/Details/" + id);
        Assert.Equal("Organizator ti je zabranio sudjelovanje na ovom događaju.", WebObrazac.Tekst(markovPogled, "#participation-status"));
        Assert.Equal("Organizator ti je zabranio sudjelovanje na ovom događaju.", WebObrazac.Poruka(await WebObrazac.Radnja(marko, id, "Join")));
        Assert.Equal(1, app.DohvatiDogadaj(id).BrojIgraca);

        Assert.Equal("Tom igraču zabranio si sudjelovanje. Prvo ga odblokiraj.",
            WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Pozovi", ("korisnikId", markoId.ToString()))));
        Assert.Equal("Taj igrač već je blokiran na ovom događaju.",
            WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Blokiraj", ("korisnikId", markoId.ToString()))));
        Assert.Equal("Ne možeš blokirati samog sebe.",
            WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Blokiraj", ("korisnikId", app.Id("OrganizatorTest").ToString()))));
        Assert.Equal("Igrač nije pronađen.", WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Blokiraj", ("korisnikId", "9999"))));
        Assert.Equal("Samo organizator može upravljati sudionicima.",
            WebObrazac.Poruka(await WebObrazac.Radnja(luka, id, "Blokiraj", ("korisnikId", markoId.ToString()))));

        var pretraga = await WebObrazac.Stranica(organizator, $"/Events/Details/{id}?pretraga=markotest");
        Assert.Equal("MarkoTest Blokiran", WebObrazac.Tekst(pretraga, ".search-result"));
        Assert.Equal("Igraču je zabranjeno sudjelovanje na ovom događaju.",
            WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Blokiraj", ("korisnikId", lukaId.ToString()))));
        Assert.Equal(StatusSudionika.Blokiran, app.StatusIgraca(id, "LukaTest"));

        Assert.Equal("Igrač je odblokiran.", WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Odblokiraj", ("korisnikId", markoId.ToString()))));
        Assert.Null(app.StatusIgraca(id, "MarkoTest"));
        Assert.Equal("Taj igrač nije blokiran na ovom događaju.",
            WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Odblokiraj", ("korisnikId", markoId.ToString()))));

        var ponovo = await WebObrazac.Radnja(marko, id, "Join");
        Assert.Equal("2 / 2", WebObrazac.BrojIgraca(ponovo));
        Assert.Equal("Prijavljen si na ovaj događaj.", WebObrazac.Tekst(ponovo, "#participation-status"));
    }

    [Fact]
    public async Task Status_PokrenutDogadajDopustaUklanjanjeAZatvorenNista()
    {
        using var app = new TestnaAplikacija();
        using var organizator = await app.Prijavi("OrganizatorTest");
        using var ana = await app.Prijavi("AnaTest");
        using var iva = await app.Prijavi("IvaTest");
        int id = await app.StvoriDogadaj(organizator, "Pokrenuti Catan");
        int anaId = app.Id("AnaTest");
        int ivaId = app.Id("IvaTest");
        await WebObrazac.Radnja(ana, id, "Join");
        await WebObrazac.Radnja(organizator, id, "Pozovi", ("korisnikId", ivaId.ToString()));
        await WebObrazac.Radnja(organizator, id, "Pokreni");

        Assert.Null((await WebObrazac.Stranica(iva, "/Events")).QuerySelector("#event-invitations"));
        Assert.Equal("Prijave za ovaj događaj su zatvorene.", WebObrazac.Tekst(await WebObrazac.Stranica(iva, "/Events/Details/" + id), "#participation-status"));
        Assert.Equal("Događaj je već pokrenut, pa su prijave zatvorene.",
            WebObrazac.Poruka(await WebObrazac.Radnja(iva, id, "OdgovoriNaPozivnicu", ("prihvati", "true"))));
        Assert.Equal("Događaj je već pokrenut, pa više ne prima pozivnice.",
            WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Pozovi", ("korisnikId", ivaId.ToString()))));

        var panel = await WebObrazac.Stranica(organizator, $"/Events/Details/{id}?pretraga=test");
        Assert.Equal("Pozivnice su zatvorene jer događaj više ne prima prijave.", WebObrazac.Tekst(panel, "#invite-players p.muted"));
        Assert.Empty(panel.QuerySelectorAll($"#invite-players form[action='/Events/Pozovi/{id}']"));
        Assert.NotEmpty(panel.QuerySelectorAll($"#invite-players form[action='/Events/Blokiraj/{id}']"));

        Assert.Equal("Igrač je uklonjen s događaja.", WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Ukloni", ("korisnikId", anaId.ToString()))));
        await WebObrazac.Radnja(organizator, id, "Blokiraj", ("korisnikId", ivaId.ToString()));
        var zatvoren = await WebObrazac.Radnja(organizator, id, "Zatvori");
        Assert.Null(zatvoren.QuerySelector("#invite-players"));
        Assert.Empty(zatvoren.QuerySelectorAll("#participants form"));

        string zabrana = "Događaj je zatvoren, pa se popis sudionika više ne mijenja.";
        Assert.Equal(zabrana, WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Ukloni", ("korisnikId", anaId.ToString()))));
        Assert.Equal(zabrana, WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Blokiraj", ("korisnikId", anaId.ToString()))));
        Assert.Equal(zabrana, WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Odblokiraj", ("korisnikId", ivaId.ToString()))));
        Assert.Equal(StatusSudionika.Blokiran, app.StatusIgraca(id, "IvaTest"));
    }
}
