using NaPotezu.Web.Data;
using NaPotezu.Web.Models;

namespace NaPotezu.SolidProvjere;

// Testna zamjena stvarne baze. Poslovni servisi koriste ista tri sučelja.
public class TestnaBaza : ICitanjeKorisnika, ISpremanjeKorisnika, IBrisanjeKorisnika
{
    private readonly List<Korisnik> _korisnici = new List<Korisnik>
    {
        new Korisnik { Id = 1, Ime = "Igrac", Email = "demo@napotezu.hr", Lozinka = "Igra123!" },
        new Korisnik { Id = 2, Ime = "Ana", Email = "ana@napotezu.hr", Lozinka = "Igra123!" }
    };

    public Task<Korisnik?> Dohvati(int id)
    {
        var korisnik = _korisnici.Find(k => k.Id == id);
        if (korisnik == null)
        {
            return Task.FromResult<Korisnik?>(null);
        }
        Korisnik kopija = new Korisnik();
        kopija.Id = korisnik.Id;
        kopija.Ime = korisnik.Ime;
        kopija.Email = korisnik.Email;
        kopija.Lozinka = korisnik.Lozinka;
        return Task.FromResult<Korisnik?>(kopija);
    }

    public Task<bool> EmailZauzet(string email, int izuzetiId)
    {
        bool zauzet = _korisnici.Any(k => k.Id != izuzetiId && k.Email.ToLower() == email);
        return Task.FromResult(zauzet);
    }

    public Task<bool> SpremiProfil(int id, string ime, string email)
    {
        var korisnik = _korisnici.Find(k => k.Id == id);
        bool zauzet = _korisnici.Any(k => k.Id != id && k.Email == email);
        if (korisnik == null || zauzet)
        {
            return Task.FromResult(false);
        }
        korisnik.Ime = ime;
        korisnik.Email = email;
        return Task.FromResult(true);
    }

    public Task<bool> SpremiLozinku(int id, string lozinka)
    {
        var korisnik = _korisnici.Find(k => k.Id == id);
        if (korisnik == null)
        {
            return Task.FromResult(false);
        }
        korisnik.Lozinka = lozinka;
        return Task.FromResult(true);
    }

    public Task<bool> Obrisi(int id)
    {
        var korisnik = _korisnici.Find(k => k.Id == id);
        bool obrisan = false;
        if (korisnik != null)
        {
            obrisan = _korisnici.Remove(korisnik);
        }
        return Task.FromResult(obrisan);
    }
}
