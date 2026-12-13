namespace NaPotezu.Web.Models;

// Model za prikaz obrasca i rezultata. Pravila provjere drže klase PraviloFiltra,
// pa ih ovdje ne ponavljamo i ostaju na jednom mjestu.
// Datumi ostaju kao tekst koji je korisnik upisao (dd.mm.gggg.), pa se ispravno
// prikazuju natrag u obrascu i kad ih kontroler odbije zbog pogrešnog oblika.
public class FiltarDogadajaModel
{
    public string? Lokacija { get; set; }

    public string? Igra { get; set; }

    public string? Od { get; set; }

    public string? Do { get; set; }

    public int BrojKriterija { get; set; }
    public int Ogranicenje { get; set; }

    public List<NadeniDogadaj> Rezultati { get; set; } = new List<NadeniDogadaj>();
}
