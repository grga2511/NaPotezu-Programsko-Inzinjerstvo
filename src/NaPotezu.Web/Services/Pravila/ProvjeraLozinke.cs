namespace NaPotezu.Web.Services.Pravila;
// O: nova pravila dodajemo kao nove izvedene klase, bez mijenjanja postojeće petlje provjere.
public class ProvjeraLozinke
{
    private readonly IEnumerable<PraviloLozinke> _pravila;

    public ProvjeraLozinke(IEnumerable<PraviloLozinke> pravila)
    {
        _pravila = pravila;
    }

    public string? Provjeri(string lozinka)
    {
        // O: nova izvedena klasa proširuje provjeru bez mijenjanja ove petlje.
        // L: svako pravilo koristimo kao PraviloLozinke, uz isti ugovor rezultata.
        foreach (PraviloLozinke pravilo in _pravila)
        {
            string? greska = pravilo.Provjeri(lozinka);
            if (greska != null)
            {
                return greska;
            }
        }
        return null;
    }
}
