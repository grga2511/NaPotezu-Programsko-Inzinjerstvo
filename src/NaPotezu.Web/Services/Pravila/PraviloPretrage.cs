namespace NaPotezu.Web.Services.Pravila;

// Ugovor za sva pravila upita: null znači uspjeh, a tekst objašnjava grešku.
// Pravilo samo provjerava tekst upita, bez pristupa korisnicima ili bazi.

// L: izvedene klase moraju poštovati isti ugovor: null znači uspjeh, a tekst opisuje grešku.
public abstract class PraviloPretrage
{
    public abstract string? Provjeri(string upit);
}
