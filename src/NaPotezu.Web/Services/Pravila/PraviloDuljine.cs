namespace NaPotezu.Web.Services.Pravila;
// L: ova klasa može se koristiti kroz bazni tip PraviloLozinke jer poštuje njegov princip.
public class PraviloDuljine : PraviloLozinke
{
    public override string? Provjeri(string lozinka)
    {
        if (lozinka.Length < 8 || lozinka.Length > 128)
        {
            return "Lozinka mora imati 8 do 128 znakova.";
        }
        return null;
    }
}
