namespace NaPotezu.Web.Services.Pravila;

// L: ova klasa može se koristiti kroz bazni tip PraviloPretrage jer poštuje njegov ugovor.
public class PraviloDuljineUpita : PraviloPretrage
{
    public override string? Provjeri(string upit)
    {
        if (upit.Length < 2)
        {
            return "Za pretragu unesi barem 2 znaka imena ili e-mail adrese.";
        }
        if (upit.Length > 254)
        {
            return "Pojam za pretragu može imati najviše 254 znaka.";
        }
        return null;
    }
}
