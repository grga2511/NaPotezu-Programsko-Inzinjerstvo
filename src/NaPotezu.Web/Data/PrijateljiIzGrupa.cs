using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

public class PrijateljiIzGrupa : ICitanjePrijatelja
{
    private readonly NaPotezuDbContext _db;

    public PrijateljiIzGrupa(NaPotezuDbContext db)
    {
        _db = db;
    }

    public Task<List<Korisnik>> Prijatelji(int korisnikId)
    {
        var mojeGrupe = _db.ClanoviGrupa
            .Where(c => c.KorisnikId == korisnikId)
            .Select(c => c.GrupaId);

        var prijatelji = _db.ClanoviGrupa
            .Where(c => mojeGrupe.Contains(c.GrupaId) && c.KorisnikId != korisnikId)
            .Select(c => c.KorisnikId)
            .Distinct();

        return _db.Korisnici
            .AsNoTracking()
            .Where(k => prijatelji.Contains(k.Id) && !k.Blokiran)
            .OrderBy(k => k.Ime)
            .ToListAsync();
    }
}
