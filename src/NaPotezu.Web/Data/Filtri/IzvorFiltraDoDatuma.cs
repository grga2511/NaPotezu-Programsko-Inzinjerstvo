using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data.Filtri;

// OBRAZAC (Factory Method): stvara filtar kraja razdoblja samo ako je datum zadan.
public class IzvorFiltraDoDatuma : IzvorFiltra
{
    public override FiltarDogadaja? Stvori(KriterijFiltra kriterij)
    {
        if (kriterij.Do == null)
        {
            return null;
        }

        // Do kraja odabranog dana, da večernji događaj ne ispadne iz rezultata.
        return new FiltarDoDatuma(kriterij.Do.Value.Date.AddDays(1).AddTicks(-1));
    }
}
