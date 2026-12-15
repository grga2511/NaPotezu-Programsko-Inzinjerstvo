namespace NaPotezu.Web.Models;

// Očišćeni kriteriji koje je korisnik upisao. Prazno polje znači da se po njemu ne filtrira.
public class KriterijFiltra
{
    public string Lokacija { get; set; } = "";
    public string Igra { get; set; } = "";
    public DateTime? Od { get; set; }
    public DateTime? Do { get; set; }
}
