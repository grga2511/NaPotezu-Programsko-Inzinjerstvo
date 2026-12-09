using NaPotezu.Web.Data;
using NaPotezu.Web.Data.Pretraga;
using NaPotezu.Web.Models;

namespace NaPotezu.SolidProvjere;

// Testna zamjena spremišta pretrage. Ima vlastiti popis korisnika, pa provjere
// pretrage ne ovise o provjerama računa koje mijenjaju i brišu podatke.
// Popis je jednak početnim podacima aplikacije, da iste provjere vrijede i za SQLite.
public class TestnaPretraga : IPretragaKorisnika
{
    private readonly List<PoljePretrage> _polja;

    private readonly List<Korisnik> _korisnici = new List<Korisnik>
    {
        new Korisnik { Id = 1, Ime = "Igrac", Email = "demo@napotezu.hr", Lozinka = "Igra123!" },
        new Korisnik { Id = 2, Ime = "Ana", Email = "ana@napotezu.hr", Lozinka = "Igra123!" },
        new Korisnik { Id = 3, Ime = "Marko", Email = "marko@napotezu.hr", Lozinka = "Igra123!" },
        new Korisnik { Id = 4, Ime = "Iva", Email = "iva@napotezu.hr", Lozinka = "Igra123!" }
    };

    // Ista polja pretrage koja koristi i stvarna baza, samo izvršena nad popisom u memoriji.
    public TestnaPretraga(IEnumerable<PoljePretrage> polja)
    {
        _polja = polja.ToList();
    }

    public Task<List<Korisnik>> Pretrazi(string upit, int izuzetiId, int najviseRezultata)
    {
        List<Func<Korisnik, bool>> uvjeti = _polja
            .Select(p => p.Uvjet(upit).Compile())
            .ToList();

        List<Korisnik> pronadeni = _korisnici
            .Where(k => k.Id != izuzetiId && uvjeti.Any(uvjet => uvjet(k)))
            .OrderBy(k => k.Ime)
            .Take(najviseRezultata)
            .Select(k => new Korisnik
            {
                Id = k.Id,
                Ime = k.Ime,
                Email = k.Email,
                Lozinka = k.Lozinka
            })
            .ToList();

        return Task.FromResult(pronadeni);
    }
}
