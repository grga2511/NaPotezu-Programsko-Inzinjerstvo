using NaPotezu.Web.Models;
using NaPotezu.Web.Services.Pravila;

namespace NaPotezu.SolidProvjere;

// O: ovo novo pravilo filtra ne zahtijeva promjenu ProvjeraFiltra ni servisa.
public class PraviloObaveznogKriterija : PraviloFiltra
{
    public override string? Provjeri(KriterijFiltra kriterij)
    {
        bool prazno = kriterij.Lokacija.Length == 0
            && kriterij.Igra.Length == 0
            && kriterij.Od == null
            && kriterij.Do == null;

        if (prazno)
        {
            return "Ispuni barem jedan kriterij filtriranja.";
        }

        return null;
    }
}
