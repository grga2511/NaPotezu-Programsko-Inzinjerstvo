using NaPotezu.Web.Data.Filtri;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

// I: filtriranje treba samo dohvat događaja, bez metoda za stvaranje,
// uređivanje ili prijavu na događaj.
public interface IFiltriranjeDogadaja
{
    Task<List<Dogadaj>> Filtriraj(FiltarDogadaja filtar, int najviseRezultata);
}
