using Moq;
using NaPotezu.DogadajiTestovi.Pomoc;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.UpravljanjeDogadajima;

namespace NaPotezu.DogadajiTestovi.Jedinicni;

public class UpravljanjeSudionicimaServiceTestovi
{
    private readonly Mock<ICitanjeDogadaja> _dogadaji = new();
    private readonly Mock<ISpremanjeDogadaja> _mjesta = new();
    private readonly Mock<ICitanjeSudionika> _sudionici = new();
    private readonly Mock<ISpremanjeSudionika> _spremanje = new();
    private readonly Mock<ICitanjePrijatelja> _prijatelji = new();
    private readonly Mock<ICitanjeKorisnika> _korisnici = new();
    private readonly Mock<IPronalazakIgraca> _pronalazak = new();
    private readonly Mock<PraviloPozivanja> _pravilo = new();

    private UpravljanjeSudionicimaService Servis()
    {
        return new UpravljanjeSudionicimaService(_dogadaji.Object, _mjesta.Object, _sudionici.Object, _spremanje.Object,
            _prijatelji.Object, _korisnici.Object, _pronalazak.Object, new ProvjeraPozivanja(new[] { _pravilo.Object }));
    }

    private Dogadaj Dogadaj(StatusDogadaja status = StatusDogadaja.Otvoren)
    {
        var dogadaj = Podaci.NoviDogadaj(id: 5, organizatorId: 1, status: status);
        _dogadaji.Setup(d => d.Dohvati(5)).ReturnsAsync(dogadaj);
        return dogadaj;
    }

    private SudionikDogadaja Zapis(int korisnikId, StatusSudionika status)
    {
        var zapis = Podaci.NoviSudionik(5, korisnikId, status);
        _sudionici.Setup(s => s.Dohvati(5, korisnikId)).ReturnsAsync(zapis);
        return zapis;
    }

    private void Korisnik(int id)
    {
        _korisnici.Setup(k => k.Dohvati(id)).ReturnsAsync(Podaci.NoviKorisnik(id));
    }

    private void NistaNijeSpremljeno()
    {
        _spremanje.Verify(s => s.Spremi(), Times.Never());
        _spremanje.Verify(s => s.Dodaj(It.IsAny<SudionikDogadaja>()), Times.Never());
        _spremanje.Verify(s => s.Obrisi(It.IsAny<SudionikDogadaja>()), Times.Never());
        _mjesta.Verify(m => m.OslobodiMjesto(It.IsAny<int>()), Times.Never());
    }

    [Fact]
    public async Task Pregled_OrganizatoruDodajePrijateljeIPretraguSamoKadaPostojiUpit()
    {
        Dogadaj();
        _sudionici.Setup(s => s.ZaDogadaj(5)).ReturnsAsync(new List<SudionikDogadaja>());
        _prijatelji.Setup(p => p.Prijatelji(1)).ReturnsAsync(new List<Korisnik> { Podaci.NoviKorisnik(3, "Marko") });
        _pronalazak.Setup(p => p.Pronadi("iva", 1)).ReturnsAsync(new RezultatPronalaska
        {
            Upit = "iva", Igraci = { new SudionikPrikaz { KorisnikId = 4, Ime = "Iva" } }
        });

        var bezUpita = await Servis().Pregled(5, 1, null);
        var sUpitom = await Servis().Pregled(5, 1, "iva");

        Assert.Equal("Marko", Assert.Single(bezUpita.Kandidati).Ime);
        Assert.Null(bezUpita.Upit);
        Assert.Equal("Iva", Assert.Single(sUpitom.RezultatiPretrage).Ime);
        _pronalazak.Verify(p => p.Pronadi(It.IsAny<string?>(), It.IsAny<int>()), Times.Once());
    }

    [Fact]
    public async Task MojePozivnice_PrikazujeSamoPozivnicePremaOtvorenimDogadajimaPoTerminu()
    {
        var kasniji = Podaci.NoviDogadaj(id: 1, termin: new DateTime(2027, 5, 1));
        var raniji = Podaci.NoviDogadaj(id: 2, termin: new DateTime(2027, 4, 1));
        _sudionici.Setup(s => s.ZaKorisnika(9)).ReturnsAsync(new List<SudionikDogadaja>
        {
            Podaci.NoviSudionik(1, 9, StatusSudionika.Pozvan, kasniji),
            Podaci.NoviSudionik(2, 9, StatusSudionika.Pozvan, raniji),
            Podaci.NoviSudionik(3, 9, StatusSudionika.Pozvan, Podaci.NoviDogadaj(id: 3, status: StatusDogadaja.Pokrenut)),
            Podaci.NoviSudionik(4, 9, StatusSudionika.Prijavljen, Podaci.NoviDogadaj(id: 4))
        });

        var pozivnice = await Servis().MojePozivnice(9);

        Assert.Equal(new[] { 2, 1 }, pozivnice.Select(p => p.DogadajId));
        Assert.Equal("Organizator", pozivnice[1].Organizator);
        Assert.Equal("Večer Catana", pozivnice[1].Naziv);
    }

    [Fact]
    public async Task Upravljanje_DopustenoSamoOrganizatoru()
    {
        Dogadaj();

        Assert.Equal(UpravljanjeSudionicimaService.SamoOrganizator, await Servis().Pozovi(5, 2, 3));
        Assert.Equal(UpravljanjeSudionicimaService.SamoOrganizator, await Servis().Ukloni(5, 2, 3));
        Assert.Equal(UpravljanjeSudionicimaService.SamoOrganizator, await Servis().Blokiraj(5, 2, 3));
        Assert.Equal(UpravljanjeSudionicimaService.SamoOrganizator, await Servis().Odblokiraj(5, 2, 3));
        NistaNijeSpremljeno();
    }

    [Fact]
    public async Task Pozovi_VracaGreskuPravilaINistaNeSprema()
    {
        var dogadaj = Dogadaj();
        Korisnik(3);
        var postojeci = Zapis(3, StatusSudionika.Pozvan);
        PozivanjeSudionika? provjereno = null;
        _pravilo.Setup(p => p.Provjeri(It.IsAny<PozivanjeSudionika>()))
            .Callback<PozivanjeSudionika>(p => provjereno = p)
            .Returns("Pozivnica već čeka");

        Assert.Equal("Pozivnica već čeka", await Servis().Pozovi(5, 1, 3));

        Assert.Same(dogadaj, provjereno!.Dogadaj);
        Assert.Equal(3, provjereno.Pozvani!.Id);
        Assert.Same(postojeci, provjereno.Postojeci);
        NistaNijeSpremljeno();
    }

    [Fact]
    public async Task Pozovi_NovomIgracuStvaraPozivnicu()
    {
        Dogadaj();
        Korisnik(3);
        SudionikDogadaja? dodan = null;
        _spremanje.Setup(s => s.Dodaj(It.IsAny<SudionikDogadaja>())).Callback<SudionikDogadaja>(s => dodan = s);

        Assert.Null(await Servis().Pozovi(5, 1, 3));

        Assert.Equal(5, dodan!.DogadajId);
        Assert.Equal(3, dodan.KorisnikId);
        Assert.Equal(StatusSudionika.Pozvan, dodan.Status);
        _spremanje.Verify(s => s.Spremi(), Times.Once());
    }

    [Fact]
    public async Task Ukloni_PrijavljenogOznacavaUklonjenimIOslobadaMjesto()
    {
        Dogadaj(StatusDogadaja.Pokrenut);
        var zapis = Zapis(3, StatusSudionika.Prijavljen);

        Assert.Null(await Servis().Ukloni(5, 1, 3));

        Assert.Equal(StatusSudionika.Uklonjen, zapis.Status);
        _spremanje.Verify(s => s.Spremi(), Times.Once());
        _mjesta.Verify(m => m.OslobodiMjesto(5), Times.Once());
    }

    [Fact]
    public async Task Blokiraj_OdbijaSebeNepostojecegIVecBlokiranog()
    {
        Dogadaj();
        Korisnik(3);
        Zapis(3, StatusSudionika.Blokiran);

        Assert.Equal("Ne možeš blokirati samog sebe.", await Servis().Blokiraj(5, 1, 1));
        Assert.Equal("Igrač nije pronađen.", await Servis().Blokiraj(5, 1, 8));
        Assert.Equal("Taj igrač već je blokiran na ovom događaju.", await Servis().Blokiraj(5, 1, 3));
        NistaNijeSpremljeno();
    }

    [Theory]
    [InlineData(StatusSudionika.Prijavljen, true)]
    [InlineData(StatusSudionika.Pozvan, false)]
    [InlineData(StatusSudionika.Uklonjen, false)]
    public async Task Blokiraj_PostojeciZapisOslobadaMjestoSamoAkoJeBioPrijavljen(StatusSudionika status, bool oslobadaMjesto)
    {
        Dogadaj(StatusDogadaja.Pokrenut);
        Korisnik(3);
        var zapis = Zapis(3, status);

        Assert.Null(await Servis().Blokiraj(5, 1, 3));

        Assert.Equal(StatusSudionika.Blokiran, zapis.Status);
        _spremanje.Verify(s => s.Dodaj(It.IsAny<SudionikDogadaja>()), Times.Never());
        _mjesta.Verify(m => m.OslobodiMjesto(5), oslobadaMjesto ? Times.Once() : Times.Never());
    }

    [Fact]
    public async Task Odgovori_PopunjenDogadajOstavljaPozivnicu()
    {
        Dogadaj();
        var zapis = Zapis(3, StatusSudionika.Pozvan);
        _mjesta.Setup(m => m.ZauzmiMjesto(5)).ReturnsAsync(false);

        var rezultat = await Servis().Odgovori(5, 3, true, Array.Empty<int>());

        Assert.Equal(SinkronizacijaPrijava.Popunjen, rezultat.Greska);
        Assert.Equal(StatusSudionika.Pozvan, zapis.Status);
        _spremanje.Verify(s => s.Spremi(), Times.Never());
    }

    [Fact]
    public async Task Odgovori_PrihvacanjeZauzimaMjestoIPrijavljuje()
    {
        Dogadaj();
        var zapis = Zapis(3, StatusSudionika.Pozvan);
        _mjesta.Setup(m => m.ZauzmiMjesto(5)).ReturnsAsync(true);

        var rezultat = await Servis().Odgovori(5, 3, true, new[] { 2 });

        Assert.Null(rezultat.Greska);
        Assert.Equal(new[] { 2, 5 }, rezultat.Prijave);
        Assert.Equal(StatusSudionika.Prijavljen, zapis.Status);
        _spremanje.Verify(s => s.Spremi(), Times.Once());
    }
}
