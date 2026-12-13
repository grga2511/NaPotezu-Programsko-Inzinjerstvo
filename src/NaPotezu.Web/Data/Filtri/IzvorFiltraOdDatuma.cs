using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data.Filtri;

// OBRAZAC (Factory Method): stvara filtar početka razdoblja samo ako je datum zadan.
public class IzvorFiltraOdDatuma : IzvorFiltra
{
    public override FiltarDogadaja? Stvori(KriterijFiltra kriterij)
    {
        if (kriterij.Od == null)
        {
            return null;
        }

        // Od ponoći, da događaj u 9 ujutro uđe u rezultat kad korisnik odabere taj dan.
        return new FiltarOdDatuma(kriterij.Od.Value.Date);
    }
}
