using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

// I: dodavanje korisnika odvojeno je od promjene i brisanja računa.
public interface IDodavanjeKorisnika
{
    Task<bool> Dodaj(Korisnik korisnik);
}
