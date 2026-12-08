using NaPotezu.Web.Services.Pravila;

namespace NaPotezu.SolidProvjere;

// O: ovo novo pravilo ne zahtijeva promjenu ProvjeraLozinke ili servisa.
public class PraviloBezRazmaka : PraviloLozinke
{
    public override string? Provjeri(string lozinka)
    {
        if (lozinka.Contains(' '))
        {
            return "Lozinka ne smije sadržavati razmake.";
        }
        return null;
    }
}
