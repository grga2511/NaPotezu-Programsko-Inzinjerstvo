using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.Pravila;

// O: nova pravila dodajemo kao nove izvedene klase, bez mijenjanja postojeće petlje provjere.
public class ProvjeraFiltra
{
    private readonly IEnumerable<PraviloFiltra> _pravila;

    public ProvjeraFiltra(IEnumerable<PraviloFiltra> pravila)
    {
        _pravila = pravila;
    }

    public string? Provjeri(KriterijFiltra kriterij)
    {
        // O: nova izvedena klasa proširuje provjeru bez mijenjanja ove petlje.
        // L: svako pravilo koristimo kao PraviloFiltra, uz isti ugovor rezultata.
        foreach (PraviloFiltra pravilo in _pravila)
        {
            string? greska = pravilo.Provjeri(kriterij);
            if (greska != null)
            {
                return greska;
            }
        }

        return null;
    }
}
