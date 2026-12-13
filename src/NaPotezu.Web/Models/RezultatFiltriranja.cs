namespace NaPotezu.Web.Models;

// Odgovor servisa: ili greška u kriterijima, ili pronađeni događaji.
public class RezultatFiltriranja
{
    public string? Greska { get; set; }
    public int Ogranicenje { get; set; }

    // Koliko je kriterija stvarno sudjelovalo u filtriranju.
    public int BrojKriterija { get; set; }

    public List<NadeniDogadaj> Dogadaji { get; set; } = new List<NadeniDogadaj>();
}
