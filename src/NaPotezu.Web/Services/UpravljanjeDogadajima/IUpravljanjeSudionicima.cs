using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public interface IUpravljanjeSudionicima
{
    Task<SudioniciDogadajaModel> Pregled(int dogadajId, int korisnikId, string? upit);
    Task<List<PozivnicaNaDogadaj>> MojePozivnice(int korisnikId);
    Task<string?> Pozovi(int dogadajId, int organizatorId, int pozvaniId);
    Task<string?> Ukloni(int dogadajId, int organizatorId, int sudionikId);
    Task<string?> Blokiraj(int dogadajId, int organizatorId, int korisnikId);
    Task<string?> Odblokiraj(int dogadajId, int organizatorId, int korisnikId);
    Task<RezultatOdgovora> Odgovori(int dogadajId, int korisnikId, bool prihvati, IReadOnlyCollection<int> prijave);
}

public class RezultatOdgovora
{
    public string? Greska { get; set; }
    public List<int> Prijave { get; set; } = new();
}
