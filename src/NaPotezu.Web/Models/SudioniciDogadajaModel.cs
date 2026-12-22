namespace NaPotezu.Web.Models;

public class SudionikPrikaz
{
    public int KorisnikId { get; set; }
    public string Ime { get; set; } = "";
}

public class SudioniciDogadajaModel
{
    public int DogadajId { get; set; }
    public bool JeOrganizator { get; set; }
    public StatusSudionika? MojStatus { get; set; }
    public List<SudionikPrikaz> Prijavljeni { get; set; } = new();
    public List<SudionikPrikaz> Pozvani { get; set; } = new();
    public List<SudionikPrikaz> Kandidati { get; set; } = new();
}

public class PozivnicaNaDogadaj
{
    public int DogadajId { get; set; }
    public string Naziv { get; set; } = "";
    public string Igra { get; set; } = "";
    public string Organizator { get; set; } = "";
    public DateTime Termin { get; set; }
}
