using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.Pravila;

// L: ova klasa može se koristiti kroz bazni tip PraviloFiltra jer poštuje njegov ugovor.
public class PraviloRasponaDatuma : PraviloFiltra
{
    public override string? Provjeri(KriterijFiltra kriterij)
    {
        if (kriterij.Od == null || kriterij.Do == null)
        {
            return null;
        }

        if (kriterij.Od.Value.Date > kriterij.Do.Value.Date)
        {
            return "Početak razdoblja ne može biti nakon kraja razdoblja.";
        }

        return null;
    }
}
