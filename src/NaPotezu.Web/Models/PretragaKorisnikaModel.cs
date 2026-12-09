namespace NaPotezu.Web.Models;

// Model samo za prikaz stranice. Pravila provjere upita žive u PraviloPretrage,
// pa ovdje namjerno nema oznaka provjere koje bi ta pravila ponavljale.
public class PretragaKorisnikaModel
{
    public string Upit { get; set; } = "";

    // Razlikuje prvi dolazak na stranicu od pretrage koja nije našla nikoga.
    public bool Pretrazeno { get; set; }

    public int Ogranicenje { get; set; }

    public List<NadeniKorisnik> Rezultati { get; set; } = new List<NadeniKorisnik>();
}
