using Microsoft.Extensions.DependencyInjection;
using NaPotezu.Web.Services.UpravljanjeDogadajima;

namespace NaPotezu.DogadajiTestovi.Jedinicni;

public class RegistracijaDogadajaTestovi
{
    [Fact]
    public void Dodaj_RegistriraPravilaPozivanjaRedoslijedomProvjere()
    {
        var servisi = new ServiceCollection();
        RegistracijaDogadaja.Dodaj(servisi);

        var pravila = servisi.Where(s => s.ServiceType == typeof(PraviloPozivanja)).Select(s => s.ImplementationType);

        Assert.Equal(new[]
        {
            typeof(PraviloOtvorenihPozivnica), typeof(PraviloAktivnogKorisnika), typeof(PraviloOrganizatora),
            typeof(PraviloBlokiranogSudionika), typeof(PraviloPostojecegSudionika), typeof(PraviloSlobodnogMjesta)
        }, pravila);
    }
}
