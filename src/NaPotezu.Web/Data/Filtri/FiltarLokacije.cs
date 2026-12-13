using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data.Filtri;

// OBRAZAC (Strategy): konkretna strategija koja sužava događaje po lokaciji.
// O: filtriranje po novom podatku dodajemo novom klasom, bez mijenjanja postojećih.
public class FiltarLokacije : FiltarDogadaja
{
    private readonly string _lokacija;

    public FiltarLokacije(string lokacija)
    {
        _lokacija = lokacija;
    }

    public override IQueryable<Dogadaj> Primijeni(IQueryable<Dogadaj> upit)
    {
        return upit.Where(d => d.Lokacija.ToLower().Contains(_lokacija));
    }
}
