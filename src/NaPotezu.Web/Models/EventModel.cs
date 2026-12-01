namespace NaPotezu.Web.Models;

public class EventModel
{
    public int Id { get; set; }
    public string Naziv { get; set; } = "";
    public string Igra { get; set; } = "";
    public string Lokacija { get; set; } = "";
    public string Termin { get; set; } = "";
    public string Opis { get; set; } = "";
    public int BrojIgraca { get; set; }
    public int MaxIgraca { get; set; }
    public bool Prijavljen { get; set; }
}
