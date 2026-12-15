using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data.Filtri;

// OBRAZAC (Factory Method): stvara filtar lokacije samo ako je korisnik upisao lokaciju.
public class IzvorFiltraLokacije : IzvorFiltra
{
    public override FiltarDogadaja? Stvori(KriterijFiltra kriterij)
    {
        if (kriterij.Lokacija.Length == 0)
        {
            return null;
        }

        return new FiltarLokacije(kriterij.Lokacija);
    }
}
