using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services;

public class AdministratorskoBrisanjeService
{
    private readonly NaPotezuDbContext _db;
    private readonly IMemoryCache _cache;
    public AdministratorskoBrisanjeService(NaPotezuDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public virtual async Task<BrisanjeKorisnikaModel?> Pregled(int id)
    {
        var korisnik = await _db.Korisnici.FindAsync(id);
        if (korisnik == null) return null;
        return new BrisanjeKorisnikaModel
        {
            Id = id, Ime = korisnik.Ime, Email = korisnik.Email,
            BrojDogadaja = await _db.Dogadaji.CountAsync(d => d.OrganizatorId == id),
            BrojGrupa = await _db.Grupe.CountAsync(g => g.AdministratorId == id)
        };
    }

    public virtual async Task<string?> Obrisi(int id, int administratorId, bool potvrda)
    {
        if (!potvrda) return "Potvrdi trajno brisanje računa i povezanih podataka.";
        if (id == administratorId) return "Ovdje ne možeš obrisati vlastiti administratorski račun.";
        using var transakcija = await _db.Database.BeginTransactionAsync();
        if (!await _db.Korisnici.AnyAsync(k => k.Id == administratorId
            && k.Uloga == Uloge.Administrator && !k.Blokiran)) return "Nemaš administratorska prava.";
        var korisnik = await _db.Korisnici.FindAsync(id);
        if (korisnik == null) return "Korisnik više ne postoji.";
        if (korisnik.Uloga == Uloge.Administrator && !await _db.Korisnici.AnyAsync(k => k.Id != id
            && k.Uloga == Uloge.Administrator && !k.Blokiran)) return "Posljednji aktivni administrator ne smije se obrisati.";
        _db.Korisnici.Remove(korisnik);
        await _db.SaveChangesAsync();
        await transakcija.CommitAsync();
        _cache.Remove("prijava-" + id);
        return null;
    }
}
