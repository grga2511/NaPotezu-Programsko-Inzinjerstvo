using Microsoft.Extensions.Caching.Memory;
using NaPotezu.Web.Data;

namespace NaPotezu.Web.Services;
// S: ovaj servis provjerava uvjete brisanja računa i provodi taj korisnički slučaj.
public class BrisanjeRacunaService
{
    private readonly ICitanjeKorisnika _citanje;
    private readonly IBrisanjeKorisnika _brisanje;
    private readonly IMemoryCache _cache;

    // I: ovaj servis nema ovisnost o sučelju za spremanje profila i lozinke.
    public BrisanjeRacunaService(ICitanjeKorisnika citanje,
        IBrisanjeKorisnika brisanje, IMemoryCache cache)
    {
        _citanje = citanje;
        _brisanje = brisanje;
        _cache = cache;
    }

    public async Task<string?> Obrisi(int id, string lozinka, bool potvrda)
    {
        if (!potvrda)
        {
            return "Potvrdi da želiš trajno obrisati račun.";
        }
        var korisnik = await _citanje.Dohvati(id);
        if (korisnik == null)
        {
            return "Korisnički račun više ne postoji.";
        }
        if (korisnik.Lozinka != lozinka)
        {
            return "Lozinka nije ispravna.";
        }
        if (korisnik.Uloga == NaPotezu.Web.Models.Uloge.Administrator)
        {
            return "Administratorski račun može obrisati drugi administrator kroz administraciju.";
        }
        if (!await _brisanje.Obrisi(id))
        {
            return "Korisnički račun više ne postoji.";
        }

        _cache.Remove("prijava-" + id);
        return null;
    }
}
