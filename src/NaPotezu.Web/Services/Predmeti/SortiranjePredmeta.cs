using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.Predmeti;

// Strategy: dva načina sortiranja koriste isto sučelje.
public interface IStrategijaSortiranja
{
    List<Predmet> Sortiraj(List<Predmet> predmeti);
}

public class SortiranjePoPrioritetu : IStrategijaSortiranja
{
    public List<Predmet> Sortiraj(List<Predmet> predmeti)
    {
        return predmeti.OrderByDescending(p => p.Prioritet)
            .ThenBy(p => p.KreiranUtc).ThenBy(p => p.Id).ToList();
    }
}

public class SortiranjePoDatumu : IStrategijaSortiranja
{
    public List<Predmet> Sortiraj(List<Predmet> predmeti)
    {
        return predmeti.OrderBy(p => p.KreiranUtc).ThenBy(p => p.Id).ToList();
    }
}
