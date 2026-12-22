using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public class ProvjeraDogadaja
{
    private readonly IEnumerable<PraviloDogadaja> _pravila;

    public ProvjeraDogadaja(IEnumerable<PraviloDogadaja> pravila)
    {
        _pravila = pravila;
    }

    public GreskaUnosa? Provjeri(DogadajUredivanjeModel model, Dogadaj dogadaj)
    {
        foreach (PraviloDogadaja pravilo in _pravila)
        {
            string? greska = pravilo.Provjeri(model, dogadaj);
            if (greska != null)
            {
                return new GreskaUnosa(pravilo.Polje, greska);
            }
        }

        return null;
    }
}
