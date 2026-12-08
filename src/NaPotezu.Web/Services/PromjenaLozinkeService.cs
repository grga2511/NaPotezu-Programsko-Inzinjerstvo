using Microsoft.Extensions.Caching.Memory;
using NaPotezu.Web.Data;
using NaPotezu.Web.Services.Pravila;

namespace NaPotezu.Web.Services;
// S: ovaj servis obrađuje promjenu lozinke, dok su HTTP zahtjevi i pristup bazi odvojeni.
public class PromjenaLozinkeService
{
    private readonly ICitanjeKorisnika _citanje;
    private readonly ISpremanjeKorisnika _spremanje;
    private readonly ProvjeraLozinke _provjera;
    private readonly IMemoryCache _cache;
    // D: servis dobiva sučelja za čitanje i spremanje, umjesto da sam stvara konkretno spremište baze.
    public PromjenaLozinkeService(ICitanjeKorisnika citanje, ISpremanjeKorisnika spremanje,
        ProvjeraLozinke provjera, IMemoryCache cache)
    {
        _citanje = citanje;
        _spremanje = spremanje;
        _provjera = provjera;
        _cache = cache;
    }

    public async Task<string?> Promijeni(int id, string trenutnaLozinka, string novaLozinka)
    {
        var korisnik = await _citanje.Dohvati(id);
        if (korisnik == null)
        {
            return "Korisnički račun više ne postoji.";
        }
        if (korisnik.Lozinka != trenutnaLozinka)
        {
            return "Trenutačna lozinka nije ispravna.";
        }
        if (novaLozinka == trenutnaLozinka)
        {
            return "Nova lozinka mora biti drugačija od trenutačne.";
        }

        string? greska = _provjera.Provjeri(novaLozinka);
        if (greska != null)
        {
            return greska;
        }
        if (!await _spremanje.SpremiLozinku(id, novaLozinka))
        {
            return "Korisnički račun više ne postoji.";
        }

        _cache.Remove("prijava-" + id);
        return null;
    }
}
