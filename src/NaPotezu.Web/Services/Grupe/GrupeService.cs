using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.Grupe;

public class GrupeService
{
    private readonly NaPotezuDbContext _db;
    public GrupeService(NaPotezuDbContext db) { _db = db; }

    public virtual Task<bool> JeAdministrator(int grupaId, int korisnikId)
    {
        return _db.Grupe.AnyAsync(g => g.Id == grupaId && g.AdministratorId == korisnikId);
    }

    public virtual Task<bool> JeClan(int grupaId, int korisnikId)
    {
        return _db.ClanoviGrupa.AnyAsync(c => c.GrupaId == grupaId && c.KorisnikId == korisnikId);
    }

    public virtual async Task<int> Stvori(GrupaFormModel model, int administratorId)
    {
        // Grupu i prvog člana spremamo zajedno. Ako nešto ne uspije, ne ostaje pola podataka.
        using var transakcija = await _db.Database.BeginTransactionAsync();
        var grupa = new Grupa
        {
            Naziv = model.Naziv.Trim(), Opis = (model.Opis ?? "").Trim(), AdministratorId = administratorId
        };
        _db.Grupe.Add(grupa);
        await _db.SaveChangesAsync();
        _db.ClanoviGrupa.Add(new ClanGrupe { GrupaId = grupa.Id, KorisnikId = administratorId });
        await _db.SaveChangesAsync();
        await transakcija.CommitAsync();
        return grupa.Id;
    }

    public virtual async Task<string?> Spremi(int id, GrupaFormModel model)
    {
        var grupa = await _db.Grupe.FindAsync(id);
        if (grupa == null) return "Grupa više ne postoji.";
        grupa.Naziv = model.Naziv.Trim();
        grupa.Opis = (model.Opis ?? "").Trim();
        await _db.SaveChangesAsync();
        return null;
    }
}
