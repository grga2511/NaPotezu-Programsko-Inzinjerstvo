using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data.Filtri;

// OBRAZAC (Factory Method): stvara filtar igre samo ako je korisnik upisao igru.
public class IzvorFiltraIgre : IzvorFiltra
{
    public override FiltarDogadaja? Stvori(KriterijFiltra kriterij)
    {
        if (kriterij.Igra.Length == 0)
        {
            return null;
        }

        return new FiltarIgre(kriterij.Igra);
    }
}
