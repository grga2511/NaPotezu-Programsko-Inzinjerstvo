using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.Grupe;

public class PozivniceService
{
    private readonly NaPotezuDbContext _db;
    public PozivniceService(NaPotezuDbContext db) { _db = db; }

    public virtual async Task<string?> Pozovi(int grupaId, string email)
    {
        email = email.Trim().ToLowerInvariant();
        var korisnik = await _db.Korisnici.FirstOrDefaultAsync(k => k.Email.Trim().ToLower() == email);
        if (korisnik == null || korisnik.Blokiran) return "Aktivan korisnik s tim e-mailom nije pronađen.";
        if (await _db.ClanoviGrupa.AnyAsync(c => c.GrupaId == grupaId && c.KorisnikId == korisnik.Id))
            return "Korisnik je već član grupe.";
        var pozivnica = await _db.Pozivnice.FirstOrDefaultAsync(p => p.GrupaId == grupaId && p.KorisnikId == korisnik.Id);
        if (pozivnica?.Status == StatusPozivnice.NaCekanju) return "Pozivnica već čeka odgovor.";
        if (pozivnica == null)
            _db.Pozivnice.Add(new Pozivnica { GrupaId = grupaId, KorisnikId = korisnik.Id });
        else pozivnica.Status = StatusPozivnice.NaCekanju;
        await _db.SaveChangesAsync();
        return null;
    }

    public virtual async Task<string?> Odgovori(int id, int korisnikId, bool prihvati)
    {
        using var transakcija = await _db.Database.BeginTransactionAsync();
        var pozivnica = await _db.Pozivnice.FirstOrDefaultAsync(p => p.Id == id && p.KorisnikId == korisnikId);
        if (pozivnica == null) return "Pozivnica nije pronađena ili nije upućena tebi.";
        if (pozivnica.Status != StatusPozivnice.NaCekanju) return "Na ovu pozivnicu već je odgovoreno.";
        pozivnica.Status = prihvati ? StatusPozivnice.Prihvacena : StatusPozivnice.Odbijena;
        if (prihvati && !await _db.ClanoviGrupa.AnyAsync(c => c.GrupaId == pozivnica.GrupaId && c.KorisnikId == korisnikId))
            _db.ClanoviGrupa.Add(new ClanGrupe { GrupaId = pozivnica.GrupaId, KorisnikId = korisnikId });
        await _db.SaveChangesAsync();
        await transakcija.CommitAsync();
        return null;
    }
}
