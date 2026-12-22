using Moq;
using NaPotezu.DogadajiTestovi.Pomoc;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.UpravljanjeDogadajima;

namespace NaPotezu.DogadajiTestovi.Jedinicni;

public class UpravljanjeDogadajimaServiceTestovi
{
    private readonly Mock<ICitanjeDogadaja> _citanje = new();
    private readonly Mock<ISpremanjeDogadaja> _spremanje = new();
    private readonly Mock<PraviloDogadaja> _pravilo = new();
    private readonly Mock<TimeProvider> _vrijeme = new();

    public UpravljanjeDogadajimaServiceTestovi()
    {
        _pravilo.SetupGet(p => p.Polje).Returns("MaxIgraca");
        _vrijeme.SetupGet(v => v.LocalTimeZone).Returns(TimeZoneInfo.Utc);
        _vrijeme.Setup(v => v.GetUtcNow()).Returns(new DateTimeOffset(2027, 1, 10, 9, 30, 0, TimeSpan.Zero));
    }

    private UpravljanjeDogadajimaService Servis()
    {
        return new UpravljanjeDogadajimaService(_citanje.Object, _spremanje.Object,
            new ProvjeraDogadaja(new[] { _pravilo.Object }), new PrikazDogadaja(), _vrijeme.Object);
    }

    private Dogadaj Postoji(Dogadaj dogadaj)
    {
        _citanje.Setup(c => c.Dohvati(dogadaj.Id)).ReturnsAsync(dogadaj);
        return dogadaj;
    }

    [Fact]
    public async Task Pokreni_OrganizatorPokreceOtvorenDogadaj()
    {
        var dogadaj = Postoji(Podaci.NoviDogadaj(id: 5, organizatorId: 1));

        Assert.Null(await Servis().Pokreni(5, 1));

        Assert.Equal(StatusDogadaja.Pokrenut, dogadaj.Status);
        _spremanje.Verify(s => s.Spremi(dogadaj), Times.Once());
    }

    [Theory]
    [InlineData(2, StatusDogadaja.Otvoren, "Samo organizator može mijenjati status događaja.")]
    [InlineData(1, StatusDogadaja.Zatvoren, "Događaj u stanju „Zatvoren” ne može se pokrenuti.")]
    public async Task Pokreni_OdbijaNedopustenePromjene(int korisnikId, StatusDogadaja status, string greska)
    {
        Postoji(Podaci.NoviDogadaj(id: 5, organizatorId: 1, status: status));

        Assert.Equal(greska, await Servis().Pokreni(5, korisnikId));
        _spremanje.Verify(s => s.Spremi(It.IsAny<Dogadaj>()), Times.Never());
    }

    [Fact]
    public void NoviObrazac_PredlazeTerminZaTjedanDanaU18Sati()
    {
        var model = Servis().NoviObrazac();

        Assert.Equal(new DateTime(2027, 1, 17, 18, 0, 0), model.Termin);
        Assert.Equal(4, model.MaxIgraca);
    }

    [Fact]
    public async Task Stvori_SpremaOcisceneVrijednostiIOrganizatoraKaoPrvogIgraca()
    {
        Dogadaj? spremljen = null;
        _spremanje.Setup(s => s.Dodaj(It.IsAny<Dogadaj>()))
            .Callback<Dogadaj>(d => { d.Id = 42; spremljen = d; })
            .Returns(Task.CompletedTask);

        int id = await Servis().Stvori(new DogadajFormModel
        {
            Naziv = " Turnir ", Igra = " Uno ", Lokacija = " Klub ", Termin = new DateTime(2027, 2, 1, 19, 0, 0), Opis = null, MaxIgraca = 6
        }, 3);

        Assert.Equal(42, id);
        Assert.Equal("Turnir", spremljen!.Naziv);
        Assert.Equal("Uno", spremljen.Igra);
        Assert.Equal("Klub", spremljen.Lokacija);
        Assert.Equal("", spremljen.Opis);
        Assert.Equal(1, spremljen.BrojIgraca);
        Assert.Equal(3, spremljen.OrganizatorId);
    }

    [Theory]
    [InlineData(2, StatusDogadaja.Otvoren, StanjeUredivanja.NijeOrganizator, UpravljanjeDogadajimaService.SamoOrganizator)]
    [InlineData(1, StatusDogadaja.Pokrenut, StanjeUredivanja.Zakljucano, "Pokrenut događaj više se ne može uređivati.")]
    public async Task Uredivanje_ZabranjenoKadaDogadajNijeTvojIliJeZakljucan(int korisnikId, StatusDogadaja status,
        StanjeUredivanja stanje, string poruka)
    {
        Postoji(Podaci.NoviDogadaj(id: 5, organizatorId: 1, status: status));

        var uredivanje = await Servis().Uredi(new DogadajUredivanjeModel { Id = 5, MaxIgraca = 4 }, korisnikId, true);

        Assert.Equal(stanje, uredivanje.Stanje);
        Assert.Equal(poruka, uredivanje.Poruka);
        _spremanje.Verify(s => s.Spremi(It.IsAny<Dogadaj>()), Times.Never());
    }

    [Fact]
    public async Task Uredi_SpremaOcisceneIzmjene()
    {
        var dogadaj = Postoji(Podaci.NoviDogadaj(id: 5, organizatorId: 1));
        var model = new DogadajUredivanjeModel { Id = 5, Lokacija = " Novi klub ", Termin = new DateTime(2027, 3, 3, 20, 0, 0), MaxIgraca = 8 };

        var rezultat = await Servis().Uredi(model, 1, true);

        Assert.Equal(StanjeUredivanja.Uspjeh, rezultat.Stanje);
        Assert.Equal("Novi klub", dogadaj.Lokacija);
        Assert.Equal(8, dogadaj.MaxIgraca);
        _spremanje.Verify(s => s.Spremi(dogadaj), Times.Once());
    }

    [Fact]
    public async Task Uredi_GreskaPravilaVracaObrazacSIzvornimNazivomIGreskom()
    {
        Postoji(Podaci.NoviDogadaj(id: 5, organizatorId: 1, brojIgraca: 3));
        _pravilo.Setup(p => p.Provjeri(It.IsAny<DogadajUredivanjeModel>(), It.IsAny<Dogadaj>())).Returns("Premalo mjesta");
        var model = new DogadajUredivanjeModel { Id = 5, Naziv = "Podmetnuto", Igra = "Podmetnuto", Lokacija = "X", MaxIgraca = 2 };

        var rezultat = await Servis().Uredi(model, 1, true);

        Assert.Equal(StanjeUredivanja.NeispravanUnos, rezultat.Stanje);
        Assert.Equal(new GreskaUnosa("MaxIgraca", "Premalo mjesta"), rezultat.Greska);
        Assert.Equal("Večer Catana", rezultat.Model!.Naziv);
        Assert.Equal("Catan", rezultat.Model.Igra);
        _spremanje.Verify(s => s.Spremi(It.IsAny<Dogadaj>()), Times.Never());
    }
}
