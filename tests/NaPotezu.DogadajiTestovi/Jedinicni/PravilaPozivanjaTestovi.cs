using Moq;
using NaPotezu.DogadajiTestovi.Pomoc;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.UpravljanjeDogadajima;

namespace NaPotezu.DogadajiTestovi.Jedinicni;

public class PravilaPozivanjaTestovi
{
    private static PozivanjeSudionika Pozivanje(StatusSudionika? postojeci = null)
    {
        return new PozivanjeSudionika
        {
            Dogadaj = Podaci.NoviDogadaj(organizatorId: 1),
            Pozvani = Podaci.NoviKorisnik(2),
            Postojeci = postojeci == null ? null : Podaci.NoviSudionik(1, 2, postojeci.Value)
        };
    }

    [Theory]
    [InlineData(StatusSudionika.Blokiran, "Tom igraču zabranio si sudjelovanje. Prvo ga odblokiraj.")]
    [InlineData(null, null)]
    public void PraviloBlokiranogSudionika_OdbijaSamoBlokiranog(StatusSudionika? postojeci, string? greska)
    {
        Assert.Equal(greska, new PraviloBlokiranogSudionika().Provjeri(Pozivanje(postojeci)));
    }

    [Fact]
    public void ProvjeraPozivanja_VracaPrvuGreskuIPrekidaProvjeru()
    {
        var prvo = new Mock<PraviloPozivanja>();
        var drugo = new Mock<PraviloPozivanja>();
        var trece = new Mock<PraviloPozivanja>(MockBehavior.Strict);
        var pozivanje = Pozivanje();
        prvo.Setup(p => p.Provjeri(pozivanje)).Returns((string?)null);
        drugo.Setup(p => p.Provjeri(pozivanje)).Returns("Druga greška");

        var greska = new ProvjeraPozivanja(new[] { prvo.Object, drugo.Object, trece.Object }).Provjeri(pozivanje);

        Assert.Equal("Druga greška", greska);
        prvo.Verify(p => p.Provjeri(pozivanje), Times.Once());
        drugo.Verify(p => p.Provjeri(pozivanje), Times.Once());
    }
}
