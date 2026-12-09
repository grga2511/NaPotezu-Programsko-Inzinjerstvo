using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

// I: pretraga treba samo traženje korisnika, bez metoda za spremanje, dodavanje ili brisanje.
public interface IPretragaKorisnika
{
    Task<List<Korisnik>> Pretrazi(string upit, int izuzetiId, int najviseRezultata);
}
