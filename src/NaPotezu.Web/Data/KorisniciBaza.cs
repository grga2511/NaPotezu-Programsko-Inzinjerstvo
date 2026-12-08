using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

// Ova klasa jedina u novom dijelu zna kako se korisnici spremaju u SQLite.
// S: ova klasa dohvaća i sprema korisnike u bazu, bez obrade obrazaca i poslovnih pravila.
public class KorisniciBaza : ICitanjeKorisnika, ISpremanjeKorisnika,
    IBrisanjeKorisnika, IDodavanjeKorisnika
{
    private readonly NaPotezuDbContext _db;

    public KorisniciBaza(NaPotezuDbContext db)
    {
        _db = db;
    }

    public async Task<Korisnik?> Dohvati(int id)
    {
        return await _db.Korisnici.AsNoTracking().FirstOrDefaultAsync(k => k.Id == id);
    }

    public async Task<bool> EmailZauzet(string email, int izuzetiId)
    {
        return await _db.Korisnici.AnyAsync(
            k => k.Id != izuzetiId && k.Email.Trim().ToLower() == email);
    }

    public async Task<bool> SpremiProfil(int id, string ime, string email)
    {
        var korisnik = await _db.Korisnici.FindAsync(id);
        if (korisnik == null)
        {
            return false;
        }

        korisnik.Ime = ime;
        korisnik.Email = email;
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return false;
        }
        return true;
    }

    public async Task<bool> SpremiLozinku(int id, string lozinka)
    {
        var korisnik = await _db.Korisnici.FindAsync(id);
        if (korisnik == null)
        {
            return false;
        }

        korisnik.Lozinka = lozinka;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Obrisi(int id)
    {
        var korisnik = await _db.Korisnici.FindAsync(id);
        if (korisnik == null)
        {
            return false;
        }

        _db.Korisnici.Remove(korisnik);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Dodaj(Korisnik korisnik)
    {
        _db.Korisnici.Add(korisnik);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return false;
        }

        return true;
    }
}
