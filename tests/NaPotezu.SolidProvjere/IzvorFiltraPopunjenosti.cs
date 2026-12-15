using NaPotezu.Web.Data.Filtri;
using NaPotezu.Web.Models;

namespace NaPotezu.SolidProvjere;

// O: novi izvor filtra uključuje se u graditelja bez ijedne izmjene njegove klase.
// Kriterij preuzima iz lokacije, samo da pokaže da izvor sam odlučuje stvara li filtar.
public class IzvorFiltraPopunjenosti : IzvorFiltra
{
    public override FiltarDogadaja? Stvori(KriterijFiltra kriterij)
    {
        if (kriterij.Lokacija != "slobodno")
        {
            return null;
        }

        return new FiltarPopunjenosti();
    }
}
