using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public abstract class PraviloDogadaja
{
    public abstract string Polje { get; }

    public abstract string? Provjeri(DogadajUredivanjeModel model, Dogadaj dogadaj);
}
