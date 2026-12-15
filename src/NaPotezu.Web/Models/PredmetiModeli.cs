using System.ComponentModel.DataAnnotations;

namespace NaPotezu.Web.Models;

public class NoviPredmetModel
{
    [Required, StringLength(100)] public string Naslov { get; set; } = "";
    [Required, StringLength(1500)] public string Opis { get; set; } = "";
    [EnumDataType(typeof(VrstaPredmeta))] public VrstaPredmeta Vrsta { get; set; }
    public int? PrijavljeniKorisnikId { get; set; }
}


public class ObradaPredmetaModel
{
    public int Id { get; set; }
    [EnumDataType(typeof(StatusPredmeta))] public StatusPredmeta Status { get; set; }
    [EnumDataType(typeof(PrioritetPredmeta))] public PrioritetPredmeta Prioritet { get; set; }
    public int? DodijeljenId { get; set; }
    [StringLength(1000)] public string? Napomena { get; set; } = "";
}
