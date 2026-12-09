using System.Linq.Expressions;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data.Pretraga;

// O: pretragu po novom podatku dodajemo novom klasom, bez mijenjanja KorisniciBaza.
public class PoljeImena : PoljePretrage
{
    public override Expression<Func<Korisnik, bool>> Uvjet(string upit)
    {
        return k => k.Ime.ToLower().Contains(upit);
    }
}
