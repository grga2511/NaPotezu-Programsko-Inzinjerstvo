using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.Predmeti;

public class ObradaPredmetaService
{
    private readonly NaPotezuDbContext _db;
    public ObradaPredmetaService(NaPotezuDbContext db) { _db = db; }

    public virtual async Task<string?> Stvori(NoviPredmetModel model, int autorId)
    {
        if (model.Vrsta == VrstaPredmeta.Prijava)
        {
            if (model.PrijavljeniKorisnikId == autorId || !await _db.Korisnici
                .AnyAsync(k => k.Id == model.PrijavljeniKorisnikId))
                return "Odaberi drugog postojećeg korisnika kojeg želiš prijaviti.";
        }
        _db.Predmeti.Add(new Predmet
        {
            Naslov = model.Naslov.Trim(), Opis = model.Opis.Trim(), Vrsta = model.Vrsta,
            AutorId = autorId, PrijavljeniKorisnikId = model.Vrsta == VrstaPredmeta.Prijava
                ? model.PrijavljeniKorisnikId : null
        });
        await _db.SaveChangesAsync();
        return null;
    }

    public virtual async Task<string?> Spremi(ObradaPredmetaModel model, int administratorId)
    {
        if (!await _db.Korisnici.AnyAsync(k => k.Id == administratorId
            && k.Uloga == Uloge.Administrator && !k.Blokiran)) return "Nemaš pravo obrađivati predmete.";
        var predmet = await _db.Predmeti.FindAsync(model.Id);
        if (predmet == null) return "Predmet više ne postoji.";
        if (model.DodijeljenId != null && !await _db.Korisnici.AnyAsync(k => k.Id == model.DodijeljenId
            && k.Uloga == Uloge.Administrator && !k.Blokiran)) return "Odaberi aktivnog administratora.";
        if (model.Status == StatusPredmeta.Rijeseno && string.IsNullOrWhiteSpace(model.Napomena))
            return "Pri rješavanju predmeta upiši odgovor ili opis rješenja.";
        if (model.Status != StatusPredmeta.Novo && model.DodijeljenId == null)
            return "Dodijeli predmet administratoru prije obrade.";
        predmet.Status = model.Status;
        predmet.Prioritet = model.Prioritet;
        predmet.DodijeljenId = model.DodijeljenId;
        predmet.Napomena = (model.Napomena ?? "").Trim();
        await _db.SaveChangesAsync();
        return null;
    }
}
