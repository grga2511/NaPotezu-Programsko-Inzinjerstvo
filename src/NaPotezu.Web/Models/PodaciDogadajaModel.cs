using System.ComponentModel.DataAnnotations;

namespace NaPotezu.Web.Models;

public abstract class PodaciDogadajaModel
{
    [Required(ErrorMessage = "Unesi lokaciju.")]
    [StringLength(150, ErrorMessage = "Lokacija može imati najviše 150 znakova.")]
    public string Lokacija { get; set; } = "";

    [Required(ErrorMessage = "Unesi vrijeme održavanja.")]
    [DataType(DataType.DateTime)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
    public DateTime? Termin { get; set; }

    [StringLength(1000, ErrorMessage = "Opis može imati najviše 1000 znakova.")]
    public string? Opis { get; set; }

    [Required(ErrorMessage = "Unesi najveći broj igrača.")]
    [Range(1, 100, ErrorMessage = "Najveći broj igrača mora biti između 1 i 100.")]
    public int? MaxIgraca { get; set; }
}
