using NaPotezu.Web.Data;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.Pravila;

namespace NaPotezu.Web.Services;

// S: ovaj servis provodi pretragu korisnika, odvojeno od HTTP-a i od rada SQLite spremišta.
// Provjeru upita prepuštamo pravilima, a traženje spremištu.
public class PretragaKorisnikaService
{
    // Ograničenje čuva stranicu preglednom i sprječava ispis cijele tablice korisnika.
    public const int NajviseRezultata = 20;

    private readonly IPretragaKorisnika _pretraga;
    private readonly ProvjeraUpita _provjera;

    // D: ovisimo o sučelju i o provjeri pravila, a ne o KorisniciBaza ili NaPotezuDbContext.
    public PretragaKorisnikaService(IPretragaKorisnika pretraga, ProvjeraUpita provjera)
    {
        _pretraga = pretraga;
        _provjera = provjera;
    }

    public async Task<RezultatPretrage> Pretrazi(int id, string? upit)
    {
        RezultatPretrage rezultat = new RezultatPretrage();
        rezultat.Ogranicenje = NajviseRezultata;

        // Suvišne razmake mičemo prije provjere, da " a " ne prođe kao dovoljno dug upit.
        rezultat.Upit = (upit ?? "").Trim();

        string? greska = _provjera.Provjeri(rezultat.Upit);
        if (greska != null)
        {
            rezultat.Greska = greska;
            return rezultat;
        }

        // izuzetiId je vlastiti račun: korisnik traži druge korisnike, ne sebe.
        List<Korisnik> korisnici = await _pretraga.Pretrazi(
            rezultat.Upit.ToLowerInvariant(), id, NajviseRezultata);

        // Prema van šaljemo samo ime, pa e-mail i lozinka ne mogu procuriti na stranicu.
        foreach (Korisnik korisnik in korisnici)
        {
            NadeniKorisnik nadeni = new NadeniKorisnik();
            nadeni.Ime = korisnik.Ime;
            rezultat.Korisnici.Add(nadeni);
        }

        return rezultat;
    }
}
