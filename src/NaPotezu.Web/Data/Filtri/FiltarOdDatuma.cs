using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data.Filtri;

// OBRAZAC (Strategy): konkretna strategija koja odbacuje događaje prije zadanog trenutka.
public class FiltarOdDatuma : FiltarDogadaja
{
    private readonly DateTime _od;

    public FiltarOdDatuma(DateTime od)
    {
        _od = od;
    }

    public override IQueryable<Dogadaj> Primijeni(IQueryable<Dogadaj> upit)
    {
        return upit.Where(d => d.Termin >= _od);
    }
}
