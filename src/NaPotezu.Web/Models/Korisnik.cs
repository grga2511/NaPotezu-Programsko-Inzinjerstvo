namespace NaPotezu.Web.Models;

public class Korisnik
{
    public int Id { get; set; }
    public string Ime { get; set; } = "";
    public string Email { get; set; } = "";
    public string Lozinka { get; set; } = "";
    public string Uloga { get; set; } = Uloge.Korisnik;
    public bool Blokiran { get; set; }

}
