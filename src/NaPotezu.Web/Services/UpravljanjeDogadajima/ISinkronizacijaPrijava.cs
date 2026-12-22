namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public interface ISinkronizacijaPrijava
{
    Task<RezultatUskladivanja> Uskladi(int korisnikId, IReadOnlyCollection<int> sesija, string? oznakaSesije);
}

public class RezultatUskladivanja
{
    public List<int> Prijave { get; set; } = new();
    public Dictionary<int, string> Odbijeni { get; set; } = new();
    public string OznakaSesije { get; set; } = "";
}
