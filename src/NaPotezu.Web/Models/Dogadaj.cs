namespace NaPotezu.Web.Models;

public class Dogadaj
{
    public int Id { get; set; }
    public string Naziv { get; set; } = "";
    public string Igra { get; set; } = "";
    public string Lokacija { get; set; } = "";
    public DateTime Termin { get; set; }
    public string Opis { get; set; } = "";
    public int MaxIgraca { get; set; }
    public int BrojIgraca { get; set; }
    public int OrganizatorId { get; set; }
    public Korisnik? Organizator { get; set; }
    public StatusDogadaja Status { get; set; }
}
