namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public class ProvjeraPozivanja
{
    private readonly IEnumerable<PraviloPozivanja> _pravila;

    public ProvjeraPozivanja(IEnumerable<PraviloPozivanja> pravila)
    {
        _pravila = pravila;
    }

    public string? Provjeri(PozivanjeSudionika pozivanje)
    {
        foreach (PraviloPozivanja pravilo in _pravila)
        {
            string? greska = pravilo.Provjeri(pozivanje);
            if (greska != null)
            {
                return greska;
            }
        }

        return null;
    }
}
