using System.ComponentModel.DataAnnotations;

namespace NaPotezu.Web.Models;

public class Grupa
{
    public int Id { get; set; }
    [Required, StringLength(80)]
    public string Naziv { get; set; } = "";
    [StringLength(500)]
    public string Opis { get; set; } = "";
    public int AdministratorId { get; set; }
    public Korisnik? Administrator { get; set; }
}

public class ClanGrupe
{
    public int Id { get; set; }
    public int GrupaId { get; set; }
    public Grupa? Grupa { get; set; }
    public int KorisnikId { get; set; }
    public Korisnik? Korisnik { get; set; }
}

public enum StatusPozivnice { NaCekanju, Prihvacena, Odbijena }

public class Pozivnica
{
    public int Id { get; set; }
    public int GrupaId { get; set; }
    public Grupa? Grupa { get; set; }
    public int KorisnikId { get; set; }
    public Korisnik? Korisnik { get; set; }
    public StatusPozivnice Status { get; set; }
}
