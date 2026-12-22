using Moq;
using NaPotezu.DogadajiTestovi.Pomoc;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services;
using NaPotezu.Web.Services.Pravila;
using NaPotezu.Web.Services.UpravljanjeDogadajima;

namespace NaPotezu.DogadajiTestovi.Jedinicni;

public class PronalazakIgracaTestovi
{
    private readonly Mock<IPretragaKorisnika> _pretraga = new();
    private readonly Mock<PraviloPretrage> _pravilo = new();

    private PronalazakIgracaIzPretrage Pronalazak()
    {
        return new PronalazakIgracaIzPretrage(_pretraga.Object, new ProvjeraUpita(new[] { _pravilo.Object }));
    }

    [Fact]
    public async Task Pronadi_PrilagodavaPretraguKorisnikaZaPozivanje()
    {
        _pravilo.Setup(p => p.Provjeri("Ana")).Returns((string?)null);
        _pretraga.Setup(p => p.Pretrazi("ana", 7, PretragaKorisnikaService.NajviseRezultata))
            .ReturnsAsync(new List<Korisnik> { Podaci.NoviKorisnik(2, "Ana"), Podaci.NoviKorisnik(3, "Anabela", blokiran: true) });

        var rezultat = await Pronalazak().Pronadi("  Ana ", 7);

        Assert.Equal("Ana", rezultat.Upit);
        Assert.Null(rezultat.Greska);
        var igrac = Assert.Single(rezultat.Igraci);
        Assert.Equal(2, igrac.KorisnikId);
        Assert.Equal("Ana", igrac.Ime);
        Assert.Null(igrac.Status);
        _pretraga.Verify(p => p.Pretrazi("ana", 7, 20), Times.Once());
    }

    [Fact]
    public async Task Pronadi_NeispravanUpitNePretrazujeKorisnike()
    {
        _pravilo.Setup(p => p.Provjeri(It.IsAny<string>())).Returns("Prekratko");

        var rezultat = await Pronalazak().Pronadi(null, 7);

        Assert.Equal("", rezultat.Upit);
        Assert.Equal("Prekratko", rezultat.Greska);
        Assert.Empty(rezultat.Igraci);
        _pravilo.Verify(p => p.Provjeri(""), Times.Once());
        _pretraga.Verify(p => p.Pretrazi(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never());
    }
}
