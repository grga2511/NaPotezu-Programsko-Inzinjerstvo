namespace NaPotezu.Web.Models;

public class OdabirKorisnika
{
    public int Id { get; set; }
    public string Ime { get; set; } = "";
}


public class PredmetDetaljiModel
{
    public Predmet Predmet { get; set; } = new();
    public ObradaPredmetaModel Obrada { get; set; } = new();
    public List<Korisnik> Administratori { get; set; } = new();
}
