using System.ComponentModel.DataAnnotations;

namespace NaPotezu.Web.Models;

public enum VrstaPredmeta { Prijava, Podrska }
public enum PrioritetPredmeta { Nizak, Srednji, Visok }
public enum StatusPredmeta { Novo, UObradi, Rijeseno }

public class Predmet
{
    public int Id { get; set; }
    [Required, StringLength(100)]
    public string Naslov { get; set; } = "";
    [Required, StringLength(1500)]
    public string Opis { get; set; } = "";
    public VrstaPredmeta Vrsta { get; set; }
    public PrioritetPredmeta Prioritet { get; set; } = PrioritetPredmeta.Srednji;
    public StatusPredmeta Status { get; set; }
    public DateTime KreiranUtc { get; set; } = DateTime.UtcNow;
    [StringLength(1000)]
    public string Napomena { get; set; } = "";
    public int? AutorId { get; set; }
    public Korisnik? Autor { get; set; }
    public int? PrijavljeniKorisnikId { get; set; }
    public Korisnik? PrijavljeniKorisnik { get; set; }
    public int? DodijeljenId { get; set; }
    public Korisnik? Dodijeljen { get; set; }
}
