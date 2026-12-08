namespace NaPotezu.Web.Services.Pravila;
// L: ova klasa može se koristiti kroz bazni tip PraviloLozinke jer poštuje njegov princip.
public class PraviloSlovaIBroja : PraviloLozinke
{
    public override string? Provjeri(string lozinka)
    {
        bool imaSlovo = false;
        bool imaBroj = false;

        foreach (char znak in lozinka)
        {
            if (char.IsLetter(znak))
            {
                imaSlovo = true;
            }
            if (char.IsDigit(znak))
            {
                imaBroj = true;
            }
        }

        if (!imaSlovo || !imaBroj)
        {
            return "Lozinka mora sadržavati barem jedno slovo i jedan broj.";
        }
        return null;
    }
}
