using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Data.Pretraga;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

// S: ova klasa jedino traži korisnike u bazi. Spremanje i brisanje računa
// ostaje posao klase KorisniciBaza, koju pretraga ne mijenja ni ne koristi.
public class PretragaKorisnikaBaza : IPretragaKorisnika
{
    private readonly NaPotezuDbContext _db;
    private readonly IEnumerable<PoljePretrage> _polja;

    // D: polja pretrage dobivamo izvana, pa ova klasa ne odlučuje po čemu se traži.
    public PretragaKorisnikaBaza(NaPotezuDbContext db, IEnumerable<PoljePretrage> polja)
    {
        _db = db;
        _polja = polja;
    }

    // Upit stiže već očišćen i u malim slovima, pa ovdje samo tražimo podudaranje.
    public async Task<List<Korisnik>> Pretrazi(string upit, int izuzetiId, int najviseRezultata)
    {
        IQueryable<Korisnik>? pogodci = null;

        // O: dodavanje novog polja pretrage ne mijenja ovu petlju.
        // Union spaja pogotke pojedinih polja i uklanja ponavljanja istog korisnika.
        foreach (PoljePretrage polje in _polja)
        {
            IQueryable<Korisnik> dio = _db.Korisnici.Where(polje.Uvjet(upit));
            pogodci = pogodci == null ? dio : pogodci.Union(dio);
        }

        if (pogodci == null)
        {
            return new List<Korisnik>();
        }

        return await pogodci
            .Where(k => k.Id != izuzetiId)
            .OrderBy(k => k.Ime)
            .Take(najviseRezultata)
            .AsNoTracking()
            .ToListAsync();
    }
}
