namespace NaPotezu.Web.Models;

public class DogadajUredivanjeModel : PodaciDogadajaModel
{
    public int Id { get; set; }

    public string Naziv { get; set; } = "";

    public string Igra { get; set; } = "";

    public int BrojIgraca { get; set; }
}
