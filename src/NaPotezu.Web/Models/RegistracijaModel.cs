using System.ComponentModel.DataAnnotations;

namespace NaPotezu.Web.Models;

public class RegistracijaModel
{
    [Required(ErrorMessage = "Unesi ime.")]
    [StringLength(60)]
    public string Ime { get; set; } = "";

    [Required(ErrorMessage = "Unesi e-mail adresu.")]
    [EmailAddress(ErrorMessage = "E-mail adresa nije ispravna.")]
    [StringLength(254)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Unesi lozinku.")]
    [DataType(DataType.Password)]
    [StringLength(128, MinimumLength = 8)]
    public string Lozinka { get; set; } = "";

    [Required(ErrorMessage = "Ponovi lozinku.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Lozinka), ErrorMessage = "Lozinke se ne podudaraju.")]
    public string PotvrdaLozinke { get; set; } = "";
}
