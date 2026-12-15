using NaPotezu.Web.Data;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.Grupe;

// Facade: kontroler preko jedne klase koristi podatke grupa i pozivnice.
public class GrupaFacade
{
    private readonly GrupeService _grupe;
    private readonly PozivniceService _pozivnice;

    public GrupaFacade(NaPotezuDbContext db)
    {
        _grupe = new GrupeService(db);
        _pozivnice = new PozivniceService(db);
    }

    public Task<bool> JeAdministrator(int grupaId, int korisnikId)
        => _grupe.JeAdministrator(grupaId, korisnikId);

    public Task<bool> JeClan(int grupaId, int korisnikId)
        => _grupe.JeClan(grupaId, korisnikId);

    public Task<int> Stvori(GrupaFormModel model, int korisnikId)
        => _grupe.Stvori(model, korisnikId);

    public async Task<string?> Uredi(int id, GrupaFormModel model, int korisnikId)
    {
        if (!await _grupe.JeAdministrator(id, korisnikId)) return "Samo administrator ove grupe smije mijenjati podatke.";
        return await _grupe.Spremi(id, model);
    }

    public async Task<string?> Pozovi(PozivanjeModel model, int korisnikId)
    {
        if (!await _grupe.JeAdministrator(model.GrupaId, korisnikId)) return "Samo administrator ove grupe smije pozivati korisnike.";
        return await _pozivnice.Pozovi(model.GrupaId, model.Email);
    }

    public Task<string?> Odgovori(int id, int korisnikId, bool prihvati)
        => _pozivnice.Odgovori(id, korisnikId, prihvati);
}
