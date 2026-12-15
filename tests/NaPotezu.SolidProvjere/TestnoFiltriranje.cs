using NaPotezu.Web.Data;
using NaPotezu.Web.Data.Filtri;
using NaPotezu.Web.Models;

namespace NaPotezu.SolidProvjere;

// Testna zamjena spremišta događaja. Ima vlastiti popis, pa provjere filtriranja
// ne ovise o ostalim provjerama. Popis je jednak početnim podacima aplikacije,
// da iste provjere vrijede i za SQLite.
public class TestnoFiltriranje : IFiltriranjeDogadaja
{
    private readonly List<Dogadaj> _dogadaji;

    public TestnoFiltriranje()
    {
        Korisnik demo = new Korisnik { Id = 1, Ime = "Igrac" };
        Korisnik ana = new Korisnik { Id = 2, Ime = "Ana" };
        Korisnik marko = new Korisnik { Id = 3, Ime = "Marko" };

        _dogadaji = new List<Dogadaj>
        {
            new Dogadaj
            {
                Id = 1,
                Naziv = "Večer Catana",
                Igra = "Catan",
                Lokacija = "Igraonica 1",
                Termin = SljedeciDan(DayOfWeek.Thursday).AddHours(18),
                BrojIgraca = 3,
                MaxIgraca = 4,
                OrganizatorId = 1,
                Organizator = demo
            },
            new Dogadaj
            {
                Id = 2,
                Naziv = "Prijateljski šah",
                Igra = "Šah",
                Lokacija = "Igraonica 2",
                Termin = SljedeciDan(DayOfWeek.Friday).AddHours(17),
                BrojIgraca = 6,
                MaxIgraca = 8,
                OrganizatorId = 2,
                Organizator = ana
            },
            new Dogadaj
            {
                Id = 3,
                Naziv = "Uno druženje",
                Igra = "Uno",
                Lokacija = "Igraonica 1",
                Termin = SljedeciDan(DayOfWeek.Saturday).AddHours(19),
                BrojIgraca = 4,
                MaxIgraca = 4,
                OrganizatorId = 3,
                Organizator = marko
            }
        };
    }

    public Task<List<Dogadaj>> Filtriraj(FiltarDogadaja filtar, int najviseRezultata)
    {
        // Isti filtar koji baza prevodi u SQL ovdje se izvršava nad popisom u memoriji.
        List<Dogadaj> pronadeni = filtar
            .Primijeni(_dogadaji.AsQueryable())
            .OrderBy(d => d.Termin)
            .Take(najviseRezultata)
            .ToList();

        return Task.FromResult(pronadeni);
    }

    // Isti izračun kao u PocetniPodaci, da se oba spremišta slažu u terminima.
    public static DateTime SljedeciDan(DayOfWeek dan)
    {
        var datum = DateTime.Today.AddDays(1);
        while (datum.DayOfWeek != dan)
        {
            datum = datum.AddDays(1);
        }

        return datum;
    }
}
