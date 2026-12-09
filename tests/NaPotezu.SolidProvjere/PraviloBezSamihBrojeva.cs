using NaPotezu.Web.Services.Pravila;

namespace NaPotezu.SolidProvjere;

// O: ovo novo pravilo upita ne zahtijeva promjenu ProvjeraUpita ni servisa pretrage.
public class PraviloBezSamihBrojeva : PraviloPretrage
{
    public override string? Provjeri(string upit)
    {
        if (upit.All(char.IsDigit))
        {
            return "Pojam za pretragu ne smije biti samo broj.";
        }
        return null;
    }
}
