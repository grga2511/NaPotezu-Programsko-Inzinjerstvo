using Moq;
using NaPotezu.AdministracijaTestovi.Pomoc;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.Grupe;
using NaPotezu.Web.Services.Moderacija;
using NaPotezu.Web.Services.Predmeti;

namespace NaPotezu.AdministracijaTestovi.Jedinicni;

public class ObrasciTestovi
{
    [Fact]
    public void Strategy_SortiraPrioritetPaDatumPaId()
    {
        var datum = new DateTime(2026, 1, 1);
        var predmeti = new List<Predmet>
        {
            new() { Id = 1, Prioritet = PrioritetPredmeta.Nizak, KreiranUtc = datum },
            new() { Id = 4, Prioritet = PrioritetPredmeta.Visok, KreiranUtc = datum.AddDays(1) },
            new() { Id = 3, Prioritet = PrioritetPredmeta.Visok, KreiranUtc = datum },
            new() { Id = 2, Prioritet = PrioritetPredmeta.Visok, KreiranUtc = datum }
        };
        IStrategijaSortiranja strategija = new SortiranjePoPrioritetu();
        Assert.Equal(new[] { 2, 3, 4, 1 }, strategija.Sortiraj(predmeti).Select(p => p.Id));
        strategija = new SortiranjePoDatumu();
        Assert.Equal(new[] { 1, 2, 3, 4 }, strategija.Sortiraj(predmeti).Select(p => p.Id));
        Assert.Equal(new[] { 1, 4, 3, 2 }, predmeti.Select(p => p.Id));
        Assert.Empty(strategija.Sortiraj(new()));
        Assert.Empty(new SortiranjePoPrioritetu().Sortiraj(new()));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FactoryMethod_StvaraOdabranuMjeru(bool blokada)
    {
        var korisnik = new Korisnik { Id = 4, Ime = "Ana" };
        TvornicaMjere tvornica = blokada ? new TvornicaBlokade() : new TvornicaUpozorenja();
        var zapis = tvornica.Primijeni(korisnik, "Razlog mjere", 2);
        Assert.Equal(blokada, korisnik.Blokiran);
        Assert.Equal(blokada ? VrstaMjere.Blokada : VrstaMjere.Upozorenje, zapis.Vrsta);
        Assert.Equal(4, zapis.KorisnikId);
        Assert.Equal(2, zapis.ModeratorId);
        Assert.Equal("Ana", zapis.ImeKorisnika);
        Assert.Equal("Razlog mjere", zapis.Razlog);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Facade_ProvjeravaVlasnikaPrijePozivanja(bool vlasnik)
    {
        var db = new MockBaza();
        var grupe = new Mock<GrupeService>(db.Db.Object);
        var pozivnice = new Mock<PozivniceService>(db.Db.Object);
        grupe.Setup(g => g.JeAdministrator(3, 1)).ReturnsAsync(vlasnik);
        pozivnice.Setup(p => p.Pozovi(3, "ana@primjer.hr")).ReturnsAsync((string?)null);
        var fasada = new GrupaFacade(grupe.Object, pozivnice.Object);
        var greska = await fasada.Pozovi(new PozivanjeModel { GrupaId = 3, Email = "ana@primjer.hr" }, 1);
        Assert.Equal(vlasnik, greska == null);
        pozivnice.Verify(p => p.Pozovi(3, "ana@primjer.hr"), vlasnik ? Times.Once() : Times.Never());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Facade_ProvjeravaVlasnikaPrijeUredivanja(bool vlasnik)
    {
        var db = new MockBaza();
        var grupe = new Mock<GrupeService>(db.Db.Object);
        var pozivnice = new Mock<PozivniceService>(db.Db.Object);
        var model = new GrupaFormModel { Naziv = "Nova grupa" };
        grupe.Setup(g => g.JeAdministrator(3, 1)).ReturnsAsync(vlasnik);
        grupe.Setup(g => g.Spremi(3, model)).ReturnsAsync((string?)null);
        var fasada = new GrupaFacade(grupe.Object, pozivnice.Object);
        Assert.Equal(vlasnik, await fasada.Uredi(3, model, 1) == null);
        grupe.Verify(g => g.Spremi(3, model), vlasnik ? Times.Once() : Times.Never());
    }

    [Fact]
    public async Task Facade_ProsljedujeOstalePozivePodsustavima()
    {
        var db = new MockBaza();
        var grupe = new Mock<GrupeService>(db.Db.Object);
        var pozivnice = new Mock<PozivniceService>(db.Db.Object);
        var model = new GrupaFormModel { Naziv = "Grupa" };
        grupe.Setup(g => g.JeAdministrator(3, 1)).ReturnsAsync(true);
        grupe.Setup(g => g.JeClan(3, 1)).ReturnsAsync(true);
        grupe.Setup(g => g.Stvori(model, 1)).ReturnsAsync(3);
        pozivnice.Setup(p => p.Odgovori(5, 1, false)).ReturnsAsync("Primjer odgovora");
        var fasada = new GrupaFacade(grupe.Object, pozivnice.Object);
        Assert.True(await fasada.JeAdministrator(3, 1));
        Assert.True(await fasada.JeClan(3, 1));
        Assert.Equal(3, await fasada.Stvori(model, 1));
        Assert.Equal("Primjer odgovora", await fasada.Odgovori(5, 1, false));
        grupe.Verify(g => g.Stvori(model, 1), Times.Once());
        pozivnice.Verify(p => p.Odgovori(5, 1, false), Times.Once());
    }
}
