namespace NaPotezu.Web.Services.Pravila;

// O: nova pravila dodajemo kao nove izvedene klase, bez mijenjanja postojeće petlje provjere.
public class ProvjeraUpita
{
    private readonly IEnumerable<PraviloPretrage> _pravila;

    public ProvjeraUpita(IEnumerable<PraviloPretrage> pravila)
    {
        _pravila = pravila;
    }

    public string? Provjeri(string upit)
    {
        // O: nova izvedena klasa proširuje provjeru bez mijenjanja ove petlje.
        // L: svako pravilo koristimo kao PraviloPretrage, uz isti ugovor rezultata.
        foreach (PraviloPretrage pravilo in _pravila)
        {
            string? greska = pravilo.Provjeri(upit);
            if (greska != null)
            {
                return greska;
            }
        }
        return null;
    }
}
