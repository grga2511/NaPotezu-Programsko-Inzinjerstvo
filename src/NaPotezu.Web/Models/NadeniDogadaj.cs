namespace NaPotezu.Web.Models;

// Prema van šaljemo samo ime organizatora, pa njegov e-mail i lozinka
// ne mogu procuriti na stranicu s rezultatima.
public class NadeniDogadaj
{
    public int Id { get; set; }
    public string Naziv { get; set; } = "";
    public string Igra { get; set; } = "";
    public string Lokacija { get; set; } = "";
    public DateTime Termin { get; set; }
    public int BrojIgraca { get; set; }
    public int MaxIgraca { get; set; }
    public string Organizator { get; set; } = "";
}
