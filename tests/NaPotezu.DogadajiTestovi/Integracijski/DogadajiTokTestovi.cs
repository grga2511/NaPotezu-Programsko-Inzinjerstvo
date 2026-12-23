using System.Net;
using NaPotezu.DogadajiTestovi.Pomoc;
using NaPotezu.Web.Models;

namespace NaPotezu.DogadajiTestovi.Integracijski;

public class DogadajiTokTestovi
{
    [Fact]
    public async Task Dogadaj_StvaranjeIUredivanjeKrozObrasce()
    {
        using var app = new TestnaAplikacija();
        using var organizator = await app.Prijavi("OrganizatorTest");
        using var igrac = await app.Prijavi("IgracTest");

        var obrazac = await WebObrazac.Stranica(organizator, "/Events/Create");
        Assert.Equal("4", obrazac.QuerySelector("#MaxIgraca")!.GetAttribute("value"));

        var neispravno = await WebObrazac.Dokument(await WebObrazac.Posalji(organizator, "/Events/Create", "/Events/Create",
            ("Naziv", ""), ("Igra", ""), ("Lokacija", ""), ("Termin", ""), ("MaxIgraca", "0")));
        Assert.Contains("Unesi naziv događaja.", neispravno.Body!.TextContent);
        Assert.Contains("Najveći broj igrača mora biti između 1 i 100.", neispravno.Body.TextContent);

        var odgovor = await WebObrazac.Posalji(organizator, "/Events/Create", "/Events/Create",
            ("Naziv", " Turnir Catana "), ("Igra", " Catan "), ("Lokacija", " Igraonica "),
            ("Termin", "2027-03-10T18:00"), ("MaxIgraca", "4"), ("Opis", " Ponesite grickalice "));
        Assert.Equal(HttpStatusCode.Redirect, odgovor.StatusCode);
        var dogadaj = app.UBazi(db => db.Dogadaji.Single(d => d.Naziv == "Turnir Catana"));
        Assert.Equal("Catan", dogadaj.Igra);
        Assert.Equal("Igraonica", dogadaj.Lokacija);
        Assert.Equal("Ponesite grickalice", dogadaj.Opis);
        Assert.Equal(1, dogadaj.BrojIgraca);
        Assert.Equal(app.Id("OrganizatorTest"), dogadaj.OrganizatorId);
        Assert.Equal(StatusDogadaja.Otvoren, dogadaj.Status);

        var detalji = await WebObrazac.Stranica(organizator, odgovor.Headers.Location!.ToString());
        Assert.Equal("Događaj je stvoren.", WebObrazac.Poruka(detalji));
        Assert.Equal("1 / 4", WebObrazac.BrojIgraca(detalji));
        Assert.NotNull(detalji.QuerySelector($"#organizer-tools a[href='/Events/Edit/{dogadaj.Id}']"));

        string uredi = "/Events/Edit/" + dogadaj.Id;
        var uredivanje = await WebObrazac.Stranica(organizator, uredi);
        Assert.Equal("Igraonica", uredivanje.QuerySelector("#Lokacija")!.GetAttribute("value"));
        Assert.Contains("trenutačno prijavljeno: 1", uredivanje.Body!.TextContent);

        var spremljeno = await WebObrazac.Posalji(organizator, uredi, uredi, ("Id", dogadaj.Id.ToString()),
            ("Lokacija", " Novi klub "), ("Termin", "2027-03-11T19:30"), ("MaxIgraca", "6"), ("Opis", ""));
        Assert.Equal(HttpStatusCode.Redirect, spremljeno.StatusCode);
        Assert.Equal("Promjene su spremljene.", WebObrazac.Poruka(await WebObrazac.Stranica(organizator, spremljeno.Headers.Location!.ToString())));
        var izmijenjen = app.DohvatiDogadaj(dogadaj.Id);
        Assert.Equal("Novi klub", izmijenjen.Lokacija);
        Assert.Equal(new DateTime(2027, 3, 11, 19, 30, 0), izmijenjen.Termin);
        Assert.Equal(6, izmijenjen.MaxIgraca);
        Assert.Equal("", izmijenjen.Opis);

        await WebObrazac.Radnja(igrac, dogadaj.Id, "Join");
        var premalo = await WebObrazac.Dokument(await WebObrazac.Posalji(organizator, uredi, uredi, ("Id", dogadaj.Id.ToString()),
            ("Lokacija", "Klub"), ("Termin", "2027-03-11T19:30"), ("MaxIgraca", "1")));
        Assert.Equal("Na događaj je već prijavljeno 2 igrača, pa najveći broj ne može biti manji od toga.",
            WebObrazac.Tekst(premalo, "span[data-valmsg-for='MaxIgraca']"));
        Assert.Contains("Turnir Catana", premalo.Body!.TextContent);

        var bezLokacije = await WebObrazac.Dokument(await WebObrazac.Posalji(organizator, uredi, uredi, ("Id", dogadaj.Id.ToString()),
            ("Lokacija", ""), ("Termin", "2027-03-11T19:30"), ("MaxIgraca", "6")));
        Assert.Equal("Unesi lokaciju.", WebObrazac.Tekst(bezLokacije, "span[data-valmsg-for='Lokacija']"));
        Assert.Equal(6, app.DohvatiDogadaj(dogadaj.Id).MaxIgraca);
        Assert.Equal("Novi klub", app.DohvatiDogadaj(dogadaj.Id).Lokacija);
    }

    [Fact]
    public async Task Dogadaj_UredujeSamoOrganizatorPostojecegDogadaja()
    {
        using var app = new TestnaAplikacija();
        using var organizator = await app.Prijavi("OrganizatorTest");
        using var stranac = await app.Prijavi("StranacTest");
        int id = await app.StvoriDogadaj(organizator, "Šahovski turnir");
        string uredi = "/Events/Edit/" + id;

        var dohvat = await stranac.GetAsync(uredi, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Redirect, dohvat.StatusCode);
        Assert.Equal("Samo organizator može uređivati ovaj događaj.",
            WebObrazac.Poruka(await WebObrazac.Stranica(stranac, dohvat.Headers.Location!.ToString())));

        var slanje = await WebObrazac.Posalji(stranac, "/Events/Details/" + id, uredi, ("Id", id.ToString()),
            ("Lokacija", "Tuđa izmjena"), ("Termin", "2027-03-11T19:30"), ("MaxIgraca", "6"));
        Assert.Equal(HttpStatusCode.Redirect, slanje.StatusCode);
        Assert.Equal("Igraonica", app.DohvatiDogadaj(id).Lokacija);

        Assert.Null((await WebObrazac.Stranica(stranac, "/Events/Details/" + id)).QuerySelector("#organizer-tools"));
        Assert.Equal(HttpStatusCode.NotFound, (await organizator.GetAsync("/Events/Edit/9999", TestContext.Current.CancellationToken)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await organizator.GetAsync("/Events/Details/9999", TestContext.Current.CancellationToken)).StatusCode);
        var nepostojeci = await WebObrazac.Posalji(organizator, uredi, "/Events/Edit/9999", ("Id", "9999"),
            ("Lokacija", "X"), ("Termin", "2027-03-11T19:30"), ("MaxIgraca", "6"));
        Assert.Equal(HttpStatusCode.NotFound, nepostojeci.StatusCode);

    }

    [Fact]
    public async Task Status_PokretanjeIZatvaranjeZakljucavaDogadaj()
    {
        using var app = new TestnaAplikacija();
        using var organizator = await app.Prijavi("OrganizatorTest");
        using var igrac = await app.Prijavi("IgracTest");
        int id = await app.StvoriDogadaj(organizator, "Uno večer");

        var otvoren = await WebObrazac.Stranica(organizator, "/Events/Details/" + id);
        Assert.Equal("Status događaja: Prijave otvorene Pokreni događaj Zatvori događaj", WebObrazac.Tekst(otvoren, "#event-status-tools"));
        Assert.Null(otvoren.QuerySelector("#event-status"));

        Assert.Equal("Samo organizator može mijenjati status događaja.", WebObrazac.Poruka(await WebObrazac.Radnja(igrac, id, "Pokreni")));
        Assert.Equal(StatusDogadaja.Otvoren, app.DohvatiDogadaj(id).Status);

        var pokrenut = await WebObrazac.Radnja(organizator, id, "Pokreni");
        Assert.Equal("Događaj je pokrenut. Prijave i pozivnice su zatvorene.", WebObrazac.Poruka(pokrenut));
        Assert.Equal("Status: U tijeku", WebObrazac.Tekst(pokrenut, "#event-status"));
        Assert.Null(pokrenut.QuerySelector($"a[href='/Events/Edit/{id}']"));
        Assert.Null(pokrenut.QuerySelector($"form[action='/Events/Pokreni/{id}']"));
        Assert.NotNull(pokrenut.QuerySelector($"form[action='/Events/Zatvori/{id}']"));
        Assert.Equal(StatusDogadaja.Pokrenut, app.DohvatiDogadaj(id).Status);

        var uredi = await organizator.GetAsync("/Events/Edit/" + id, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Redirect, uredi.StatusCode);
        Assert.Equal("Pokrenut događaj više se ne može uređivati.",
            WebObrazac.Poruka(await WebObrazac.Stranica(organizator, uredi.Headers.Location!.ToString())));
        Assert.Equal("Događaj u stanju „U tijeku” ne može se pokrenuti.", WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Pokreni")));

        var popis = await WebObrazac.Stranica(igrac, "/Events");
        var kartica = popis.QuerySelectorAll("article.event-card").Single(k => k.TextContent.Contains("Uno večer"));
        Assert.Equal("U tijeku", kartica.QuerySelector(".badge")!.TextContent);

        var zatvoren = await WebObrazac.Radnja(organizator, id, "Zatvori");
        Assert.Equal("Događaj je zatvoren.", WebObrazac.Poruka(zatvoren));
        Assert.Equal("Status događaja: Zatvoren Događaj je zatvoren i više se ne može mijenjati.", WebObrazac.Tekst(zatvoren, "#event-status-tools"));
        Assert.Equal("Događaj u stanju „Zatvoren” ne može se zatvoriti.", WebObrazac.Poruka(await WebObrazac.Radnja(organizator, id, "Zatvori")));
        Assert.Equal(StatusDogadaja.Zatvoren, app.DohvatiDogadaj(id).Status);

        int drugi = await app.StvoriDogadaj(organizator, "Odmah zatvoren");
        Assert.Equal("Događaj je zatvoren.", WebObrazac.Poruka(await WebObrazac.Radnja(organizator, drugi, "Zatvori")));
        Assert.Equal(StatusDogadaja.Zatvoren, app.DohvatiDogadaj(drugi).Status);
    }
}
