using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

public class SpremisteSudionika : ICitanjeSudionika, ISpremanjeSudionika
{
    private readonly NaPotezuDbContext _db;

    public SpremisteSudionika(NaPotezuDbContext db)
    {
        _db = db;
    }

    public Task<List<SudionikDogadaja>> ZaDogadaj(int dogadajId)
    {
        return _db.SudioniciDogadaja
            .Include(s => s.Korisnik)
            .Where(s => s.DogadajId == dogadajId)
            .OrderBy(s => s.Korisnik!.Ime)
            .ToListAsync();
    }

    public Task<List<SudionikDogadaja>> ZaKorisnika(int korisnikId)
    {
        return _db.SudioniciDogadaja
            .Include(s => s.Dogadaj)
            .ThenInclude(d => d!.Organizator)
            .Where(s => s.KorisnikId == korisnikId)
            .ToListAsync();
    }

    public Task<SudionikDogadaja?> Dohvati(int dogadajId, int korisnikId)
    {
        return _db.SudioniciDogadaja
            .FirstOrDefaultAsync(s => s.DogadajId == dogadajId && s.KorisnikId == korisnikId);
    }

    public void Dodaj(SudionikDogadaja sudionik)
    {
        _db.SudioniciDogadaja.Add(sudionik);
    }

    public void Obrisi(SudionikDogadaja sudionik)
    {
        _db.SudioniciDogadaja.Remove(sudionik);
    }

    public Task Spremi()
    {
        return _db.SaveChangesAsync();
    }
}
