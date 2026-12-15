using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.Moderacija;

public interface IModeratorskaMjera
{
    ModeratorskaEvidencija Izvrsi(Korisnik korisnik, string razlog);
}

public class Upozorenje : IModeratorskaMjera
{
    public ModeratorskaEvidencija Izvrsi(Korisnik korisnik, string razlog)
    {
        return new ModeratorskaEvidencija
        {
            KorisnikId = korisnik.Id, ImeKorisnika = korisnik.Ime,
            Vrsta = VrstaMjere.Upozorenje, Razlog = razlog
        };
    }
}

public class Blokada : IModeratorskaMjera
{
    public ModeratorskaEvidencija Izvrsi(Korisnik korisnik, string razlog)
    {
        korisnik.Blokiran = true;
        return new ModeratorskaEvidencija
        {
            KorisnikId = korisnik.Id, ImeKorisnika = korisnik.Ime,
            Vrsta = VrstaMjere.Blokada, Razlog = razlog
        };
    }
}

// Factory Method: izvedene tvornice odlučuju koju će konkretnu mjeru stvoriti.
public abstract class TvornicaMjere
{
    protected abstract IModeratorskaMjera StvoriMjeru();

    public ModeratorskaEvidencija Primijeni(Korisnik korisnik, string razlog, int moderatorId)
    {
        IModeratorskaMjera mjera = StvoriMjeru();
        var zapis = mjera.Izvrsi(korisnik, razlog);
        zapis.ModeratorId = moderatorId;
        return zapis;
    }
}

public class TvornicaUpozorenja : TvornicaMjere
{
    protected override IModeratorskaMjera StvoriMjeru() => new Upozorenje();
}

public class TvornicaBlokade : TvornicaMjere
{
    protected override IModeratorskaMjera StvoriMjeru() => new Blokada();
}
