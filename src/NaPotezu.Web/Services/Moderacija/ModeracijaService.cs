using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.Moderacija;

public class ModeracijaService
{
    private readonly NaPotezuDbContext _db;
    private readonly IMemoryCache _cache;

    public ModeracijaService(NaPotezuDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public virtual async Task<string?> Primijeni(MjeraModel model, int moderatorId)
    {
        var moderator = await _db.Korisnici.FindAsync(moderatorId);
        if (moderator == null || moderator.Blokiran ||
            (moderator.Uloga != Uloge.Moderator && moderator.Uloga != Uloge.Administrator))
            return "Nemaš pravo moderirati korisnike.";
        var korisnik = await _db.Korisnici.FindAsync(model.KorisnikId);
        if (korisnik == null) return "Korisnik više ne postoji.";
        if (korisnik.Uloga != Uloge.Korisnik || korisnik.Id == moderatorId)
            return "Mjere su dopuštene samo nad običnim korisničkim računima.";
        if (korisnik.Blokiran) return "Korisnik je već blokiran.";
        if (string.IsNullOrWhiteSpace(model.Razlog) || model.Razlog.Length > 500) return "Upiši razlog do 500 znakova.";
        TvornicaMjere tvornica;
        if (model.Vrsta == VrstaMjere.Upozorenje)
        {
            tvornica = new TvornicaUpozorenja();
        }
        else if (model.Vrsta == VrstaMjere.Blokada)
        {
            tvornica = new TvornicaBlokade();
        }
        else
        {
            return "Odaberi postojeću mjeru.";
        }
        _db.ModeratorskeEvidencije.Add(tvornica.Primijeni(korisnik, model.Razlog.Trim(), moderatorId));
        await _db.SaveChangesAsync();
        if (korisnik.Blokiran) _cache.Remove("prijava-" + korisnik.Id);
        return null;
    }
}
