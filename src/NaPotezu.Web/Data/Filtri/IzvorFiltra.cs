using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data.Filtri;

// OBRAZAC (Factory Method / tvornička metoda): izvedene klase odlučuju koji se
// konkretni FiltarDogadaja stvara. Graditelj zna samo za ovaj bazni tip,
// pa ne mora poznavati nijedan pojedini filtar ni njegov konstruktor.

// Ugovor: null znači da korisnik taj kriterij nije ispunio, pa filtra nema.
// L: izvedene klase ne smiju baciti iznimku na prazan kriterij, nego vratiti null.
public abstract class IzvorFiltra
{
    public abstract FiltarDogadaja? Stvori(KriterijFiltra kriterij);
}
