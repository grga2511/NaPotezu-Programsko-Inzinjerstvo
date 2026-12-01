using System.ComponentModel.DataAnnotations;

namespace NaPotezu.Web.Models;

public class LoginModel
{
    [Required(ErrorMessage = "Unesi e-mail adresu.")]
    [EmailAddress(ErrorMessage = "E-mail adresa nije ispravna.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Unesi lozinku.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    public string? ReturnUrl { get; set; }
}
