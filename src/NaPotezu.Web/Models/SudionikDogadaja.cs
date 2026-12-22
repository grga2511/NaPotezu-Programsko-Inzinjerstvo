namespace NaPotezu.Web.Models;

public enum StatusSudionika
{
    Prijavljen,
    Pozvan,
    Uklonjen,
    Blokiran
}

public class SudionikDogadaja
{
    public int Id { get; set; }
    public int DogadajId { get; set; }
    public Dogadaj? Dogadaj { get; set; }
    public int KorisnikId { get; set; }
    public Korisnik? Korisnik { get; set; }
    public StatusSudionika Status { get; set; }
}
