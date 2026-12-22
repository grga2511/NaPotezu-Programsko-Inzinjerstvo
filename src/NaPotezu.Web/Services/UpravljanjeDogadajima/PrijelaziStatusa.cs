using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public static class PrijelaziStatusa
{
    private static readonly Dictionary<StatusDogadaja, StatusDogadaja[]> Dopusteni = new()
    {
        [StatusDogadaja.Otvoren] = new[] { StatusDogadaja.Pokrenut, StatusDogadaja.Zatvoren },
        [StatusDogadaja.Pokrenut] = new[] { StatusDogadaja.Zatvoren },
        [StatusDogadaja.Zatvoren] = Array.Empty<StatusDogadaja>()
    };

    public static bool Dopusten(StatusDogadaja iz, StatusDogadaja u)
    {
        return Dopusteni.TryGetValue(iz, out var ciljevi) && ciljevi.Contains(u);
    }
}
