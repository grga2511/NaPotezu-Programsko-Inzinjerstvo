using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.Pravila;

// Ugovor za sva pravila filtra: null znači uspjeh, a tekst objašnjava grešku.
// Pravilo samo provjerava upisane kriterije, bez pristupa događajima ili bazi.

// L: izvedene klase moraju poštovati isti ugovor: null znači uspjeh, a tekst opisuje grešku.
public abstract class PraviloFiltra
{
    public abstract string? Provjeri(KriterijFiltra kriterij);
}
