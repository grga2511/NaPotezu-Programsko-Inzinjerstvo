using System.ComponentModel.DataAnnotations;

namespace NaPotezu.Web.Models;

public enum VrstaMjere { Upozorenje, Blokada }

public class ModeratorskaEvidencija
{
    public int Id { get; set; }
    public int? KorisnikId { get; set; }
    public Korisnik? Korisnik { get; set; }
    public int? ModeratorId { get; set; }
    public Korisnik? Moderator { get; set; }
    [StringLength(100)]
    public string ImeKorisnika { get; set; } = "";
    [Required, StringLength(500)]
    public string Razlog { get; set; } = "";
    public VrstaMjere Vrsta { get; set; }
    public DateTime KreiranaUtc { get; set; } = DateTime.UtcNow;
}
