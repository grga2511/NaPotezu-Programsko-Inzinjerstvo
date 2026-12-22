using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public class PraviloKapaciteta : PraviloDogadaja
{
    public override string Polje => nameof(DogadajUredivanjeModel.MaxIgraca);

    public override string? Provjeri(DogadajUredivanjeModel model, Dogadaj dogadaj)
    {
        if (model.MaxIgraca.HasValue && model.MaxIgraca.Value < dogadaj.BrojIgraca)
        {
            return $"Na događaj je već prijavljeno {dogadaj.BrojIgraca} igrača, pa najveći broj ne može biti manji od toga.";
        }

        return null;
    }
}
