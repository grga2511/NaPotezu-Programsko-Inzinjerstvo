using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public enum StanjeUredivanja
{
    Uspjeh,
    NijePronaden,
    NijeOrganizator,
    NeispravanUnos,
    Zakljucano
}

public record GreskaUnosa(string Polje, string Poruka);

public class RezultatUredivanja
{
    public StanjeUredivanja Stanje { get; init; }
    public string? Poruka { get; init; }
    public GreskaUnosa? Greska { get; init; }
    public DogadajUredivanjeModel? Model { get; init; }
}
