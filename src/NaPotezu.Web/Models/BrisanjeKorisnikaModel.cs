namespace NaPotezu.Web.Models;

public class BrisanjeKorisnikaModel
{
    public int Id { get; set; }
    public string Ime { get; set; } = "";
    public string Email { get; set; } = "";
    public int BrojDogadaja { get; set; }
    public int BrojGrupa { get; set; }
    public bool Potvrda { get; set; }
}
