using System.ComponentModel.DataAnnotations;

namespace NaPotezu.Web.Models;

public class GrupaFormModel
{
    [Required, StringLength(80)] public string Naziv { get; set; } = "";
    [StringLength(500)] public string? Opis { get; set; } = "";
}


public class PozivanjeModel
{
    public int GrupaId { get; set; }
    [Required, EmailAddress, StringLength(254)] public string Email { get; set; } = "";
}
