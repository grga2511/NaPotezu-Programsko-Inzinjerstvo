using NaPotezu.Web.Data.Filtri;
using NaPotezu.Web.Models;

namespace NaPotezu.SolidProvjere;

// O: ova nova strategija filtriranja ne zahtijeva promjenu KompozitniFiltar,
// GraditeljFiltra ni servisa. Dokazuje da je filtriranje otvoreno za proširenje.
public class FiltarPopunjenosti : FiltarDogadaja
{
    public override IQueryable<Dogadaj> Primijeni(IQueryable<Dogadaj> upit)
    {
        return upit.Where(d => d.BrojIgraca < d.MaxIgraca);
    }
}
