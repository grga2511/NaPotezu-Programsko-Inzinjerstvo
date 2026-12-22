namespace NaPotezu.Web.Models;

public class SudionikPrikaz
{
    public int KorisnikId { get; set; }
    public string Ime { get; set; } = "";
    public StatusSudionika? Status { get; set; }
}

public class SudioniciDogadajaModel
{
    public int DogadajId { get; set; }
    public bool JeOrganizator { get; set; }
    public StatusSudionika? MojStatus { get; set; }

    public StatusDogadaja Status { get; set; }
    public string NazivStatusa { get; set; } = "";
    public bool PrimaPrijave { get; set; }
    public bool DopustaOdjavu { get; set; }
    public bool DopustaPozivnice { get; set; }
    public bool DopustaUpravljanje { get; set; }
    public bool MozePokrenuti { get; set; }
    public bool MozeZatvoriti { get; set; }

    public List<SudionikPrikaz> Prijavljeni { get; set; } = new();
    public List<SudionikPrikaz> Pozvani { get; set; } = new();
    public List<SudionikPrikaz> Blokirani { get; set; } = new();
    public List<SudionikPrikaz> Kandidati { get; set; } = new();

    public string? Upit { get; set; }
    public string? GreskaPretrage { get; set; }
    public List<SudionikPrikaz> RezultatiPretrage { get; set; } = new();
}

public class PozivnicaNaDogadaj
{
    public int DogadajId { get; set; }
    public string Naziv { get; set; } = "";
    public string Igra { get; set; } = "";
    public string Organizator { get; set; } = "";
    public DateTime Termin { get; set; }
}

public class PopisDogadajaModel
{
    public List<EventModel> Dogadaji { get; set; } = new();
    public Dictionary<int, string> Statusi { get; set; } = new();
}
