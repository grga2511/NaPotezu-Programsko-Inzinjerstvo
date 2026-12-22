using NaPotezu.Web.Data;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.Pravila;

namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public class PronalazakIgracaIzPretrage : IPronalazakIgraca
{
    private readonly IPretragaKorisnika _pretraga;
    private readonly ProvjeraUpita _provjera;

    public PronalazakIgracaIzPretrage(IPretragaKorisnika pretraga, ProvjeraUpita provjera)
    {
        _pretraga = pretraga;
        _provjera = provjera;
    }

    public async Task<RezultatPronalaska> Pronadi(string? upit, int organizatorId)
    {
        var rezultat = new RezultatPronalaska { Upit = (upit ?? "").Trim() };

        rezultat.Greska = _provjera.Provjeri(rezultat.Upit);
        if (rezultat.Greska != null)
        {
            return rezultat;
        }

        var korisnici = await _pretraga.Pretrazi(
            rezultat.Upit.ToLowerInvariant(),
            organizatorId,
            PretragaKorisnikaService.NajviseRezultata);

        rezultat.Igraci = korisnici
            .Where(k => !k.Blokiran)
            .Select(k => new SudionikPrikaz { KorisnikId = k.Id, Ime = k.Ime })
            .ToList();

        return rezultat;
    }
}
