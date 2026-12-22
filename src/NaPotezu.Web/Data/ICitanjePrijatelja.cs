using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

public interface ICitanjePrijatelja
{
    Task<List<Korisnik>> Prijatelji(int korisnikId);
}
