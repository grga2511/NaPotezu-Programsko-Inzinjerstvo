using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data.Filtri;

// OBRAZAC (Strategy): konkretna strategija koja sužava događaje po igri.
// O: filtriranje po novom podatku dodajemo novom klasom, bez mijenjanja postojećih.
public class FiltarIgre : FiltarDogadaja
{
    private readonly string _igra;

    public FiltarIgre(string igra)
    {
        _igra = igra;
    }

    public override IQueryable<Dogadaj> Primijeni(IQueryable<Dogadaj> upit)
    {
        return upit.Where(d => d.Igra.ToLower().Contains(_igra));
    }
}
