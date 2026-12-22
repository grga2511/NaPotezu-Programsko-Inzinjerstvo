using NaPotezu.Web.Models;
using NaPotezu.Web.Services.UpravljanjeDogadajima;

namespace NaPotezu.DogadajiTestovi.Jedinicni;

public class PravilaStatusaTestovi
{
    [Theory]
    [InlineData(StatusDogadaja.Otvoren, typeof(PravilaOtvorenog), "Prijave otvorene")]
    [InlineData(StatusDogadaja.Pokrenut, typeof(PravilaPokrenutog), "U tijeku")]
    [InlineData(StatusDogadaja.Zatvoren, typeof(PravilaZatvorenog), "Zatvoren")]
    public void Za_OdabireStrategijuPremaStatusu(StatusDogadaja status, Type tip, string naziv)
    {
        var pravila = PravilaStatusa.Za(status);

        Assert.IsType(tip, pravila);
        Assert.Equal(status, pravila.Status);
        Assert.Equal(naziv, pravila.Naziv);
    }

    [Theory]
    [InlineData(StatusDogadaja.Otvoren, true, true, true, true, true)]
    [InlineData(StatusDogadaja.Pokrenut, false, false, false, false, true)]
    [InlineData(StatusDogadaja.Zatvoren, false, false, false, false, false)]
    public void Provjere_DopustajuSamoOnoStoStatusDopusta(StatusDogadaja status,
        bool prijava, bool odjava, bool pozivnica, bool uredivanje, bool upravljanje)
    {
        var pravila = PravilaStatusa.Za(status);

        Assert.Equal(prijava, pravila.ProvjeriPrijavu() == null);
        Assert.Equal(odjava, pravila.ProvjeriOdjavu() == null);
        Assert.Equal(pozivnica, pravila.ProvjeriPozivnicu() == null);
        Assert.Equal(uredivanje, pravila.ProvjeriUredivanje() == null);
        Assert.Equal(upravljanje, pravila.ProvjeriUpravljanjeSudionicima() == null);
    }

    [Theory]
    [InlineData(StatusDogadaja.Otvoren, StatusDogadaja.Pokrenut, true)]
    [InlineData(StatusDogadaja.Zatvoren, StatusDogadaja.Otvoren, false)]
    public void PrijelaziStatusa_DopustajuSamoKretanjeUnaprijed(StatusDogadaja iz, StatusDogadaja u, bool dopusten)
    {
        Assert.Equal(dopusten, PrijelaziStatusa.Dopusten(iz, u));
    }
}
