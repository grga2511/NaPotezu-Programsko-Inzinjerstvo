using System.ComponentModel.DataAnnotations;

namespace NaPotezu.Web.Models;

public class ProfilModel
{
    [Required(ErrorMessage = "Unesi ime.")]
    [StringLength(60, ErrorMessage = "Ime može imati najviše 60 znakova.")]
    public string Ime { get; set; } = "";

    [Required(ErrorMessage = "Unesi e-mail adresu.")]
    [EmailAddress(ErrorMessage = "E-mail adresa nije ispravna.")]
    [StringLength(254)]
    public string Email { get; set; } = "";
}
