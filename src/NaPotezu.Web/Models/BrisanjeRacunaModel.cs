using System.ComponentModel.DataAnnotations;

namespace NaPotezu.Web.Models;

public class BrisanjeRacunaModel
{
    [Required(ErrorMessage = "Unesi lozinku za potvrdu brisanja.")]
    [DataType(DataType.Password)]
    public string Lozinka { get; set; } = "";

    public bool PotvrdaBrisanja { get; set; }
}
