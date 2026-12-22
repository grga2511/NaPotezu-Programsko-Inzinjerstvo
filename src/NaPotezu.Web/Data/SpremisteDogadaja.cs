using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

public class SpremisteDogadaja : ICitanjeDogadaja, ISpremanjeDogadaja
{
    private readonly NaPotezuDbContext _db;

    public SpremisteDogadaja(NaPotezuDbContext db)
    {
        _db = db;
    }

    public Task<List<Dogadaj>> DohvatiSve()
    {
        return _db.Dogadaji
            .AsNoTracking()
            .Include(d => d.Organizator)
            .OrderBy(d => d.Termin)
            .ToListAsync();
    }

    public Task<Dogadaj?> DohvatiSOrganizatorom(int id)
    {
        return _db.Dogadaji
            .AsNoTracking()
            .Include(d => d.Organizator)
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<Dogadaj?> Dohvati(int id)
    {
        return await _db.Dogadaji.FindAsync(id);
    }

    public Task<bool> Postoji(int id)
    {
        return _db.Dogadaji.AnyAsync(d => d.Id == id);
    }

    public async Task Dodaj(Dogadaj dogadaj)
    {
        _db.Dogadaji.Add(dogadaj);
        await _db.SaveChangesAsync();
    }

    public async Task Spremi(Dogadaj dogadaj)
    {
        if (_db.Entry(dogadaj).State == EntityState.Detached)
        {
            _db.Dogadaji.Update(dogadaj);
        }

        await _db.SaveChangesAsync();
    }

    public async Task<bool> ZauzmiMjesto(int dogadajId)
    {
        var promijenjeno = await _db.Dogadaji
            .Where(d => d.Id == dogadajId && d.BrojIgraca < d.MaxIgraca)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.BrojIgraca, d => d.BrojIgraca + 1));

        return promijenjeno == 1;
    }

    public Task OslobodiMjesto(int dogadajId)
    {
        return _db.Dogadaji
            .Where(d => d.Id == dogadajId && d.BrojIgraca > 1)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.BrojIgraca, d => d.BrojIgraca - 1));
    }
}
