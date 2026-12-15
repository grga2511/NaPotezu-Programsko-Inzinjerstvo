using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.Pravila;

// L: ova klasa može se koristiti kroz bazni tip PraviloFiltra jer poštuje njegov ugovor.
// Granice prate najveće duljine stupaca Lokacija i Igra u bazi.
public class PraviloDuljineFiltra : PraviloFiltra
{
    public override string? Provjeri(KriterijFiltra kriterij)
    {
        if (kriterij.Lokacija.Length > 150)
        {
            return "Lokacija može imati najviše 150 znakova.";
        }

        if (kriterij.Igra.Length > 100)
        {
            return "Naziv igre može imati najviše 100 znakova.";
        }

        return null;
    }
}
