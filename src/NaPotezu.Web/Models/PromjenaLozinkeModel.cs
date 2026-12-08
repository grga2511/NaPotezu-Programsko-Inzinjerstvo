using System.ComponentModel.DataAnnotations;

namespace NaPotezu.Web.Models;

public class PromjenaLozinkeModel
{
    [Required(ErrorMessage = "Unesi trenutačnu lozinku.")]
    [DataType(DataType.Password)]
    public string TrenutnaLozinka { get; set; } = "";

    [Required(ErrorMessage = "Unesi novu lozinku.")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "Lozinka mora imati 8 do 128 znakova.")]
    [DataType(DataType.Password)]
    public string NovaLozinka { get; set; } = "";

    [Required(ErrorMessage = "Ponovi novu lozinku.")]
    [Compare(nameof(NovaLozinka), ErrorMessage = "Lozinke se ne podudaraju.")]
    [DataType(DataType.Password)]
    public string PotvrdaLozinke { get; set; } = "";
}
