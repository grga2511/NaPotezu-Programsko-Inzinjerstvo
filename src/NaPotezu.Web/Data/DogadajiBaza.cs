using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Data.Filtri;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

// S: ova klasa jedino dohvaća filtrirane događaje iz baze. Stvaranje, uređivanje
// i prijave ostaju posao EventsControllera, koji filtriranje ne mijenja ni ne koristi.
public class DogadajiBaza : IFiltriranjeDogadaja
{
    private readonly NaPotezuDbContext _db;

    // D: ovisimo o kontekstu baze, ali filtar dobivamo izvana,
    // pa ova klasa ne odlučuje po čemu se filtrira.
    public DogadajiBaza(NaPotezuDbContext db)
    {
        _db = db;
    }

    public async Task<List<Dogadaj>> Filtriraj(FiltarDogadaja filtar, int najviseRezultata)
    {
        IQueryable<Dogadaj> upit = _db.Dogadaji.Include(d => d.Organizator);

        // Kompozit sam prolazi kroz svoje dijelove, pa ovdje nema petlje po kriterijima.
        upit = filtar.Primijeni(upit);

        return await upit
            .OrderBy(d => d.Termin)
            .Take(najviseRezultata)
            .AsNoTracking()
            .ToListAsync();
    }
}
