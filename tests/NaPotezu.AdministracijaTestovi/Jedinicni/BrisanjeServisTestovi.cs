using Microsoft.Extensions.Caching.Memory;
using Moq;
using NaPotezu.AdministracijaTestovi.Pomoc;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services;

namespace NaPotezu.AdministracijaTestovi.Jedinicni;

public class BrisanjeServisTestovi
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Pregled_VracaKorisnikaIBrojPovezanihZapisa(bool postoji)
    {
        var baza = new MockBaza();
        if (postoji) baza.DodajKorisnika(2);
        baza.Dogadaji.Add(new Dogadaj { OrganizatorId = 2 });
        baza.Dogadaji.Add(new Dogadaj { OrganizatorId = 3 });
        baza.Grupe.Add(new Grupa { AdministratorId = 2 });
        var rezultat = await new AdministratorskoBrisanjeService(baza.Db.Object, Mock.Of<IMemoryCache>()).Pregled(2);
        if (!postoji) Assert.Null(rezultat);
        else
        {
            Assert.NotNull(rezultat); Assert.Equal(2, rezultat.Id);
            Assert.Equal("Korisnik 2", rezultat.Ime); Assert.Equal("test2@primjer.hr", rezultat.Email);
            Assert.Equal(1, rezultat.BrojDogadaja); Assert.Equal(1, rezultat.BrojGrupa);
        }
    }

    [Theory]
    [InlineData("bez-potvrde", "Potvrdi")]
    [InlineData("vlastiti-racun", "vlastiti")]
    [InlineData("nepostojeci-admin", "Nemaš administratorska")]
    [InlineData("obicni-korisnik", "Nemaš administratorska")]
    [InlineData("blokiran-admin", "Nemaš administratorska")]
    [InlineData("nepostojeci-cilj", "više ne postoji")]
    public async Task Obrisi_OdbijaNedopustenoBrisanje(string slucaj, string poruka)
    {
        var baza = new MockBaza();
        var admin = baza.DodajKorisnika(1, Uloge.Administrator);
        var cilj = baza.DodajKorisnika(2);
        if (slucaj == "nepostojeci-admin") baza.Korisnici.Remove(admin);
        if (slucaj == "obicni-korisnik") admin.Uloga = Uloge.Korisnik;
        if (slucaj == "blokiran-admin") admin.Blokiran = true;
        if (slucaj == "nepostojeci-cilj") baza.Korisnici.Remove(cilj);
        var cache = new Mock<IMemoryCache>();
        var servis = new AdministratorskoBrisanjeService(baza.Db.Object, cache.Object);
        string? greska = await servis.Obrisi(slucaj == "vlastiti-racun" ? 1 : 2, 1, slucaj != "bez-potvrde");
        Assert.Contains(poruka, greska);
        baza.ProvjeriSpremanje(Times.Never());
        cache.Verify(c => c.Remove(It.IsAny<object>()), Times.Never());
    }

    [Theory]
    [InlineData(Uloge.Korisnik)]
    [InlineData(Uloge.Administrator)]
    public async Task Obrisi_BriseDrugiRacunIPonistavaPrijavu(string uloga)
    {
        var baza = new MockBaza();
        baza.DodajKorisnika(1, Uloge.Administrator);
        baza.DodajKorisnika(2, uloga);
        var cache = new Mock<IMemoryCache>();
        Assert.Null(await new AdministratorskoBrisanjeService(baza.Db.Object, cache.Object).Obrisi(2, 1, true));
        Assert.Equal(1, Assert.Single(baza.Korisnici).Id);
        baza.ProvjeriSpremanje(Times.Once());
        baza.Transakcija.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Once());
        cache.Verify(c => c.Remove("prijava-2"), Times.Once());
    }
}
