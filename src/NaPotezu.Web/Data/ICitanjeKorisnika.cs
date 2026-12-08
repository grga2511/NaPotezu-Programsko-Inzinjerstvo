using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

// I: čitanje ne zahtijeva metode za promjenu ili brisanje.
public interface ICitanjeKorisnika
{
    Task<Korisnik?> Dohvati(int id);
    Task<bool> EmailZauzet(string email, int izuzetiId);
}
