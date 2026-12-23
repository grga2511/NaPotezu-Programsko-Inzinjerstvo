using NaPotezu.DogadajiTestovi.Pomoc;
using NaPotezu.Web.Services.UpravljanjeDogadajima;

namespace NaPotezu.DogadajiTestovi.Jedinicni;

public class PrikazDogadajaTestovi
{
    [Fact]
    public void Prikazi_PrepisujePodatkeIOrganizatoraRacunaKaoPrijavljenog()
    {
        var dogadaj = Podaci.NoviDogadaj(id: 7, organizatorId: 1, brojIgraca: 2, maxIgraca: 5);

        var zaOrganizatora = new PrikazDogadaja().Prikazi(dogadaj, Array.Empty<int>(), 1);
        var zaDrugoga = new PrikazDogadaja().Prikazi(dogadaj, Array.Empty<int>(), 9);

        Assert.Equal(7, zaOrganizatora.Id);
        Assert.Equal("Večer Catana", zaOrganizatora.Naziv);
        Assert.Equal("Organizator", zaOrganizatora.Organizator);
        Assert.Equal(2, zaOrganizatora.BrojIgraca);
        Assert.Equal(5, zaOrganizatora.MaxIgraca);
        Assert.True(zaOrganizatora.JeOrganizator);
        Assert.True(zaOrganizatora.Prijavljen);
        Assert.False(zaDrugoga.JeOrganizator);
        Assert.False(zaDrugoga.Prijavljen);
    }
}
