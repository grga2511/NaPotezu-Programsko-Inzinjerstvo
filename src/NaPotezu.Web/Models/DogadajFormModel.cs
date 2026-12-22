using System.ComponentModel.DataAnnotations;

namespace NaPotezu.Web.Models;

public class DogadajFormModel : PodaciDogadajaModel
{
    public DogadajFormModel()
    {
        MaxIgraca = 4;
    }

    [Required(ErrorMessage = "Unesi naziv događaja.")]
    [StringLength(100, ErrorMessage = "Naziv može imati najviše 100 znakova.")]
    public string Naziv { get; set; } = "";

    [Required(ErrorMessage = "Unesi naziv igre.")]
    [StringLength(100, ErrorMessage = "Naziv igre može imati najviše 100 znakova.")]
    public string Igra { get; set; } = "";
}
