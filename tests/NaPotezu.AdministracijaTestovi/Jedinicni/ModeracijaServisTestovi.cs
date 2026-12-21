using Microsoft.Extensions.Caching.Memory;
using Moq;
using NaPotezu.AdministracijaTestovi.Pomoc;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.Moderacija;

namespace NaPotezu.AdministracijaTestovi.Jedinicni;

public class ModeracijaServisTestovi
{
    [Theory]
    [InlineData(VrstaMjere.Upozorenje, Uloge.Moderator)]
    [InlineData(VrstaMjere.Blokada, Uloge.Moderator)]
    [InlineData(VrstaMjere.Upozorenje, Uloge.Administrator)]
    public async Task Primijeni_SpremaMjeruIBlokadaPonistavaPrijavu(VrstaMjere vrsta, string uloga)
    {
        var baza = new MockBaza();
        baza.DodajKorisnika(1, uloga);
        var korisnik = baza.DodajKorisnika(2);
        var cache = new Mock<IMemoryCache>();
        var model = new MjeraModel { KorisnikId = 2, Vrsta = vrsta, Razlog = " Razlog " };
        Assert.Null(await new ModeracijaService(baza.Db.Object, cache.Object).Primijeni(model, 1));
        var zapis = Assert.Single(baza.Mjere);
        Assert.Equal(2, zapis.KorisnikId); Assert.Equal(1, zapis.ModeratorId);
        Assert.Equal("Razlog", zapis.Razlog); Assert.Equal(vrsta, zapis.Vrsta);
        Assert.Equal(vrsta == VrstaMjere.Blokada, korisnik.Blokiran);
        baza.ProvjeriSpremanje(Times.Once());
        cache.Verify(c => c.Remove("prijava-2"), vrsta == VrstaMjere.Blokada ? Times.Once() : Times.Never());
    }

    [Theory]
    [InlineData("nedostaje-moderator", "Nemaš pravo")]
    [InlineData("blokiran-moderator", "Nemaš pravo")]
    [InlineData("obicni-korisnik", "Nemaš pravo")]
    [InlineData("nedostaje-korisnik", "više ne postoji")]
    [InlineData("administrator", "običnim korisničkim")]
    [InlineData("sam-sebe", "običnim korisničkim")]
    [InlineData("vec-blokiran", "već blokiran")]
    [InlineData("prazan-razlog", "Upiši razlog")]
    [InlineData("dug-razlog", "Upiši razlog")]
    [InlineData("nepoznata-mjera", "postojeću mjeru")]
    public async Task Primijeni_OdbijaNeispravneZahtjeve(string slucaj, string poruka)
    {
        var baza = new MockBaza();
        var moderator = baza.DodajKorisnika(1, Uloge.Moderator);
        var korisnik = baza.DodajKorisnika(2);
        var model = new MjeraModel { KorisnikId = 2, Razlog = "Razlog" };
        if (slucaj == "nedostaje-moderator") baza.Korisnici.Remove(moderator);
        if (slucaj == "blokiran-moderator") moderator.Blokiran = true;
        if (slucaj == "obicni-korisnik") moderator.Uloga = Uloge.Korisnik;
        if (slucaj == "nedostaje-korisnik") baza.Korisnici.Remove(korisnik);
        if (slucaj == "administrator") korisnik.Uloga = Uloge.Administrator;
        if (slucaj == "sam-sebe") model.KorisnikId = 1;
        if (slucaj == "vec-blokiran") korisnik.Blokiran = true;
        if (slucaj == "prazan-razlog") model.Razlog = " ";
        if (slucaj == "dug-razlog") model.Razlog = new string('a', 501);
        if (slucaj == "nepoznata-mjera") model.Vrsta = (VrstaMjere)99;
        var cache = new Mock<IMemoryCache>();
        Assert.Contains(poruka, await new ModeracijaService(baza.Db.Object, cache.Object).Primijeni(model, 1));
        Assert.Empty(baza.Mjere);
        baza.ProvjeriSpremanje(Times.Never());
        cache.Verify(c => c.Remove(It.IsAny<object>()), Times.Never());
    }
}
