using System.ComponentModel.DataAnnotations;

namespace NaPotezu.Web.Models;

public class MjeraModel
{
    public int KorisnikId { get; set; }
    [EnumDataType(typeof(VrstaMjere))] public VrstaMjere Vrsta { get; set; }
    [Required, StringLength(500)] public string Razlog { get; set; } = "";
}
