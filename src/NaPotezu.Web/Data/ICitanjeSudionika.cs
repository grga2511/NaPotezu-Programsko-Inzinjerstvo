using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

public interface ICitanjeSudionika
{
    Task<List<SudionikDogadaja>> ZaDogadaj(int dogadajId);
    Task<List<SudionikDogadaja>> ZaKorisnika(int korisnikId);
    Task<SudionikDogadaja?> Dohvati(int dogadajId, int korisnikId);
}
