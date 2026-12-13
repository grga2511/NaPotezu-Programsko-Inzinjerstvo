using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data.Filtri;

// OBRAZAC (Strategy / strategija): ovo je sučelje obitelji algoritama filtriranja.
// Svaki konkretni filtar je jedan zamjenjivi algoritam, a onaj tko ga koristi
// ne zna koji je kriterij u pitanju, nego samo poziva Primijeni.

// Ugovor za sve filtre: filtar smije samo suziti upit, nikad ga proširiti.
// Upit stiže očišćen i u malim slovima, pa ga filtar više ne mijenja.

// L: izvedene klase moraju vratiti upit koji se može prevesti u SQL
// i jednako tako izvršiti nad popisom u memoriji.
public abstract class FiltarDogadaja
{
    public abstract IQueryable<Dogadaj> Primijeni(IQueryable<Dogadaj> upit);
}
