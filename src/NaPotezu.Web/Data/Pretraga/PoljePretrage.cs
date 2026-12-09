using System.Linq.Expressions;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data.Pretraga;

// Ugovor za sva polja pretrage: vraćamo uvjet koji kaže podudara li se korisnik s upitom.
// Upit stiže očišćen i u malim slovima, pa ga polje više ne mijenja.

// L: izvedene klase moraju vratiti jednostavan uvjet koji se može prevesti u SQL
// i jednako tako izvršiti nad popisom u memoriji.
public abstract class PoljePretrage
{
    public abstract Expression<Func<Korisnik, bool>> Uvjet(string upit);
}
