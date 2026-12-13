using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data.Filtri;

// OBRAZAC (Strategy): konkretna strategija koja odbacuje događaje poslije zadanog trenutka.
public class FiltarDoDatuma : FiltarDogadaja
{
    private readonly DateTime _do;

    public FiltarDoDatuma(DateTime doTrenutka)
    {
        _do = doTrenutka;
    }

    public override IQueryable<Dogadaj> Primijeni(IQueryable<Dogadaj> upit)
    {
        return upit.Where(d => d.Termin <= _do);
    }
}
