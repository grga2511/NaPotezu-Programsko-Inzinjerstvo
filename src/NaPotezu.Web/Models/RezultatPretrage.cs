namespace NaPotezu.Web.Models;

// Odgovor servisa pretrage. Servis ga stvara, a kontroler iz njega puni model za prikaz.
public class RezultatPretrage
{
    // Upit bez suvišnih razmaka, onakav kakav je stvarno pretražen.
    public string Upit { get; set; } = "";

    // null znači da je pretraga obavljena, inače objašnjava zašto nije.
    public string? Greska { get; set; }

    public List<NadeniKorisnik> Korisnici { get; set; } = new List<NadeniKorisnik>();

    public int Ogranicenje { get; set; }
}
