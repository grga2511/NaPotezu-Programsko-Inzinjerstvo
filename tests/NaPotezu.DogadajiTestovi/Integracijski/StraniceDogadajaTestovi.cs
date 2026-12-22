using NaPotezu.DogadajiTestovi.Pomoc;

namespace NaPotezu.DogadajiTestovi.Integracijski;

public class StraniceDogadajaTestovi
{
    [Fact]
    public async Task Detalji_PanelSudionikaVidiSamoOrganizator()
    {
        using var app = new TestnaAplikacija();
        using var organizator = await app.Prijavi("OrganizatorTest");
        using var igrac = await app.Prijavi("IgracTest");
        int id = await app.StvoriDogadaj(organizator, "Panel");

        var organizatorVidi = await WebObrazac.Stranica(organizator, "/Events/Details/" + id);
        Assert.Equal("Prijavljeni igrači (0)", WebObrazac.Tekst(organizatorVidi, "#participants h3"));
        Assert.Equal("Još se nitko nije prijavio.", WebObrazac.Tekst(organizatorVidi, "#participants p.muted"));
        Assert.Contains("Nitko nije blokiran.", WebObrazac.Tekst(organizatorVidi, "#participants"));
        Assert.NotNull(organizatorVidi.QuerySelector("#invite-players form[method='get'] input[name='pretraga']"));
        Assert.Null(organizatorVidi.QuerySelector("#prijatelj"));

        var igracVidi = await WebObrazac.Stranica(igrac, "/Events/Details/" + id);
        Assert.Null(igracVidi.QuerySelector("#participants"));
        Assert.Null(igracVidi.QuerySelector("#event-status-tools"));
        Assert.Null(igracVidi.QuerySelector("#invite-players"));

        await WebObrazac.Radnja(igrac, id, "Join");
        var sudionik = await WebObrazac.Stranica(organizator, "/Events/Details/" + id);
        Assert.Equal("Prijavljeni igrači (1)", WebObrazac.Tekst(sudionik, "#participants h3"));
        Assert.Equal("IgracTest Ukloni s događaja Blokiraj", WebObrazac.Tekst(sudionik, "#participants .inline-actions"));
    }

    [Fact]
    public async Task Obrasci_StvaranjeIUredivanjeImajuSvaPolja()
    {
        using var app = new TestnaAplikacija();
        using var organizator = await app.Prijavi("OrganizatorTest");
        int id = await app.StvoriDogadaj(organizator, "Obrazac");

        var stvaranje = await WebObrazac.Stranica(organizator, "/Events/Create");
        foreach (var polje in new[] { "Naziv", "Igra", "Lokacija", "Termin", "MaxIgraca", "Opis" })
        {
            Assert.NotNull(stvaranje.QuerySelector($"#event-form [name='{polje}']"));
        }

        Assert.Equal("Najveći broj igrača:", WebObrazac.Tekst(stvaranje, "label[for='MaxIgraca']"));
        Assert.Equal("datetime-local", stvaranje.QuerySelector("#Termin")!.GetAttribute("type"));

        var uredivanje = await WebObrazac.Stranica(organizator, "/Events/Edit/" + id);
        Assert.Null(uredivanje.QuerySelector("#event-form [name='Naziv']"));
        Assert.Null(uredivanje.QuerySelector("#event-form [name='Igra']"));
        Assert.Equal(id.ToString(), uredivanje.QuerySelector("#event-form input[name='Id']")!.GetAttribute("value"));
        Assert.Equal("Obrazac (Catan)", WebObrazac.Tekst(uredivanje, ".form-panel p"));
        Assert.Equal("Najveći broj igrača (trenutačno prijavljeno: 1):", WebObrazac.Tekst(uredivanje, "label[for='MaxIgraca']"));
        Assert.Equal("2027-03-10T18:00", uredivanje.QuerySelector("#Termin")!.GetAttribute("value"));
        Assert.NotNull(uredivanje.QuerySelector($"a[href='/Events/Details/{id}']"));
    }
}
