using Moq;
using NaPotezu.DogadajiTestovi.Pomoc;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.UpravljanjeDogadajima;

namespace NaPotezu.DogadajiTestovi.Jedinicni;

public class SinkronizacijaPrijavaTestovi
{
    private const int Igrac = 9;

    private readonly Mock<ICitanjeSudionika> _sudionici = new();
    private readonly Mock<ISpremanjeSudionika> _spremanje = new();
    private readonly Mock<ICitanjeDogadaja> _dogadaji = new();
    private readonly Mock<ISpremanjeDogadaja> _mjesta = new();
    private readonly List<SudionikDogadaja> _zapisi = new();

    public SinkronizacijaPrijavaTestovi()
    {
        _sudionici.Setup(s => s.ZaKorisnika(Igrac)).ReturnsAsync(_zapisi);
        _mjesta.Setup(m => m.ZauzmiMjesto(It.IsAny<int>())).ReturnsAsync(true);
    }

    private Task<RezultatUskladivanja> Uskladi(string? oznaka, params int[] sesija)
    {
        return new SinkronizacijaPrijava(_sudionici.Object, _spremanje.Object, _dogadaji.Object, _mjesta.Object)
            .Uskladi(Igrac, sesija, oznaka);
    }

    private Dogadaj Dogadaj(int id, StatusDogadaja status = StatusDogadaja.Otvoren)
    {
        var dogadaj = Podaci.NoviDogadaj(id: id, organizatorId: 1, status: status);
        _dogadaji.Setup(d => d.Dohvati(id)).ReturnsAsync(dogadaj);
        return dogadaj;
    }

    private SudionikDogadaja Zapis(int dogadajId, StatusSudionika status, StatusDogadaja statusDogadaja = StatusDogadaja.Otvoren)
    {
        var zapis = Podaci.NoviSudionik(dogadajId, Igrac, status, Podaci.NoviDogadaj(id: dogadajId, status: statusDogadaja));
        _zapisi.Add(zapis);
        return zapis;
    }

    [Theory]
    [InlineData(StatusSudionika.Uklonjen, SinkronizacijaPrijava.Uklonjen)]
    [InlineData(StatusSudionika.Blokiran, SinkronizacijaPrijava.Blokiran)]
    public async Task Uskladi_UklonjenIBlokiranSeNeMoguPrijavitiKrozSesiju(StatusSudionika status, string razlog)
    {
        Zapis(1, status);

        var rezultat = await Uskladi(null, 1);

        Assert.Empty(rezultat.Prijave);
        Assert.Equal(razlog, rezultat.Odbijeni[1]);
        _mjesta.Verify(m => m.ZauzmiMjesto(It.IsAny<int>()), Times.Never());
    }

    [Fact]
    public async Task Uskladi_PokrenutDogadajOdbijaNovuPrijavu()
    {
        Dogadaj(1, StatusDogadaja.Pokrenut);

        var rezultat = await Uskladi(null, 1);

        Assert.Empty(rezultat.Prijave);
        Assert.Equal("Događaj je već pokrenut, pa su prijave zatvorene.", rezultat.Odbijeni[1]);
        _mjesta.Verify(m => m.ZauzmiMjesto(It.IsAny<int>()), Times.Never());
    }

    [Fact]
    public async Task Uskladi_NovaPrijavaZauzimaMjestoISpremaSudionika()
    {
        Dogadaj(1);
        SudionikDogadaja? dodan = null;
        _spremanje.Setup(s => s.Dodaj(It.IsAny<SudionikDogadaja>())).Callback<SudionikDogadaja>(s => dodan = s);

        var rezultat = await Uskladi(null, 1, 1);

        Assert.Equal(new[] { 1 }, rezultat.Prijave);
        Assert.Equal("9:1", rezultat.OznakaSesije);
        Assert.Equal(StatusSudionika.Prijavljen, dodan!.Status);
        _mjesta.Verify(m => m.ZauzmiMjesto(1), Times.Once());
        _spremanje.Verify(s => s.Spremi(), Times.Once());
    }

    [Fact]
    public async Task Uskladi_OdjavaUOvojSesijiBriseZapisIOslobadaMjesto()
    {
        var zapis = Zapis(1, StatusSudionika.Prijavljen);

        var rezultat = await Uskladi("9:1");

        Assert.Empty(rezultat.Prijave);
        _spremanje.Verify(s => s.Obrisi(zapis), Times.Once());
        _mjesta.Verify(m => m.OslobodiMjesto(1), Times.Once());
    }

    [Fact]
    public async Task Uskladi_OdjavaSPokrenutogDogadajaSeOdbija()
    {
        Zapis(1, StatusSudionika.Prijavljen, StatusDogadaja.Pokrenut);

        var rezultat = await Uskladi("9:1");

        Assert.Equal(new[] { 1 }, rezultat.Prijave);
        Assert.Equal("Događaj je već pokrenut, pa se više ne možeš odjaviti.", rezultat.Odbijeni[1]);
        _mjesta.Verify(m => m.OslobodiMjesto(It.IsAny<int>()), Times.Never());
    }

    [Fact]
    public async Task Uskladi_PrijavaSDrugogUredajaDolaziUSesiju()
    {
        Zapis(2, StatusSudionika.Prijavljen);

        var rezultat = await Uskladi("9:");

        Assert.Equal(new[] { 2 }, rezultat.Prijave);
        Assert.Equal("9:2", rezultat.OznakaSesije);
    }
}
