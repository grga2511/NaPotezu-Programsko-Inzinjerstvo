using Moq;
using NaPotezu.DogadajiTestovi.Pomoc;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.UpravljanjeDogadajima;

namespace NaPotezu.DogadajiTestovi.Jedinicni;

public class ProvjeraDogadajaTestovi
{
    [Theory]
    [InlineData(2, 3, "Na događaj je već prijavljeno 3 igrača, pa najveći broj ne može biti manji od toga.")]
    [InlineData(3, 3, null)]
    public void PraviloKapaciteta_NeDopustaManjeMjestaOdPrijavljenih(int? max, int prijavljeno, string? greska)
    {
        var pravilo = new PraviloKapaciteta();
        var model = new DogadajUredivanjeModel { MaxIgraca = max };

        Assert.Equal("MaxIgraca", pravilo.Polje);
        Assert.Equal(greska, pravilo.Provjeri(model, Podaci.NoviDogadaj(brojIgraca: prijavljeno)));
    }

    [Fact]
    public void Provjeri_VracaGreskuSPoljemPrvogPravilaKojeNeProlazi()
    {
        var model = new DogadajUredivanjeModel();
        var dogadaj = Podaci.NoviDogadaj();
        var prolazi = new Mock<PraviloDogadaja>();
        var neProlazi = new Mock<PraviloDogadaja>();
        var nePoziva = new Mock<PraviloDogadaja>(MockBehavior.Strict);
        prolazi.Setup(p => p.Provjeri(model, dogadaj)).Returns((string?)null);
        neProlazi.SetupGet(p => p.Polje).Returns("Lokacija");
        neProlazi.Setup(p => p.Provjeri(model, dogadaj)).Returns("Neispravna lokacija");

        var greska = new ProvjeraDogadaja(new[] { prolazi.Object, neProlazi.Object, nePoziva.Object }).Provjeri(model, dogadaj);

        Assert.Equal(new GreskaUnosa("Lokacija", "Neispravna lokacija"), greska);
    }
}
