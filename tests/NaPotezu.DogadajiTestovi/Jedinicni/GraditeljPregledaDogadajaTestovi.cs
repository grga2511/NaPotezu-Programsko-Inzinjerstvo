using NaPotezu.DogadajiTestovi.Pomoc;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.UpravljanjeDogadajima;

namespace NaPotezu.DogadajiTestovi.Jedinicni;

public class GraditeljPregledaDogadajaTestovi
{
    private static List<SudionikDogadaja> Zapisi() => new()
    {
        Podaci.NoviSudionik(1, 2, StatusSudionika.Prijavljen, ime: "Ana"),
        Podaci.NoviSudionik(1, 3, StatusSudionika.Pozvan, ime: "Marko"),
        Podaci.NoviSudionik(1, 4, StatusSudionika.Blokiran, ime: "Iva"),
        Podaci.NoviSudionik(1, 5, StatusSudionika.Uklonjen, ime: "Luka")
    };

    [Theory]
    [InlineData(StatusDogadaja.Otvoren, "Prijave otvorene", true, true, true, true, true, true)]
    [InlineData(StatusDogadaja.Pokrenut, "U tijeku", false, false, false, true, false, true)]
    [InlineData(StatusDogadaja.Zatvoren, "Zatvoren", false, false, false, false, false, false)]
    public void Konstruktor_PostavljaZastaviceIzStrategijeIPrijelaza(StatusDogadaja status, string naziv,
        bool prijave, bool odjava, bool pozivnice, bool upravljanje, bool pokreni, bool zatvori)
    {
        var model = new GraditeljPregledaDogadaja(Podaci.NoviDogadaj(id: 7, status: status), 1).Izgradi();

        Assert.Equal(7, model.DogadajId);
        Assert.True(model.JeOrganizator);
        Assert.Equal(status, model.Status);
        Assert.Equal(naziv, model.NazivStatusa);
        Assert.Equal(prijave, model.PrimaPrijave);
        Assert.Equal(odjava, model.DopustaOdjavu);
        Assert.Equal(pozivnice, model.DopustaPozivnice);
        Assert.Equal(upravljanje, model.DopustaUpravljanje);
        Assert.Equal(pokreni, model.MozePokrenuti);
        Assert.Equal(zatvori, model.MozeZatvoriti);
    }

    [Fact]
    public void SaZapisima_OrganizatoruRazvrstavaSudionikePoStatusu()
    {
        var graditelj = new GraditeljPregledaDogadaja(Podaci.NoviDogadaj(organizatorId: 1), 1);

        var model = graditelj.SaZapisima(Zapisi(), 1).Izgradi();

        Assert.True(graditelj.ZaOrganizatora);
        Assert.Null(model.MojStatus);
        Assert.Equal("Ana", Assert.Single(model.Prijavljeni).Ime);
        Assert.Equal("Marko", Assert.Single(model.Pozvani).Ime);
        Assert.Equal("Iva", Assert.Single(model.Blokirani).Ime);
        Assert.DoesNotContain(model.Prijavljeni.Concat(model.Pozvani).Concat(model.Blokirani), s => s.KorisnikId == 5);
    }

    [Fact]
    public void SaPretragom_DodajeStatusSvakogPronadenogIgraca()
    {
        var pretraga = new RezultatPronalaska
        {
            Upit = "a",
            Igraci =
            {
                new SudionikPrikaz { KorisnikId = 1, Ime = "Organizator" },
                new SudionikPrikaz { KorisnikId = 2, Ime = "Ana" },
                new SudionikPrikaz { KorisnikId = 4, Ime = "Iva" },
                new SudionikPrikaz { KorisnikId = 6, Ime = "Petra" }
            }
        };

        var model = new GraditeljPregledaDogadaja(Podaci.NoviDogadaj(organizatorId: 1), 1)
            .SaZapisima(Zapisi(), 1)
            .SaPretragom(pretraga)
            .Izgradi();

        Assert.Equal("a", model.Upit);
        Assert.Equal(new[] { 2, 4, 6 }, model.RezultatiPretrage.Select(r => r.KorisnikId));
        Assert.Equal(new StatusSudionika?[] { StatusSudionika.Prijavljen, StatusSudionika.Blokiran, null },
            model.RezultatiPretrage.Select(r => r.Status));
    }
}
