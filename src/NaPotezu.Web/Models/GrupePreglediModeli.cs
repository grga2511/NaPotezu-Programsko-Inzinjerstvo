namespace NaPotezu.Web.Models;

public class GrupePregledModel
{
    public List<Grupa> Grupe { get; set; } = new();
    public List<Pozivnica> Pozivnice { get; set; } = new();
}


public class GrupaDetaljiModel
{
    public Grupa Grupa { get; set; } = new();
    public List<ClanGrupe> Clanovi { get; set; } = new();
    public List<Pozivnica> Pozivnice { get; set; } = new();
    public bool JeAdministrator { get; set; }
}
