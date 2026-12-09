namespace NaPotezu.Web.Services.Pravila;

// Ugovor za sva pravila: null znači uspjeh, a tekst objašnjava grešku.
// Pravilo samo provjerava tekst lozinke, bez pristupa korisnicima ili bazi.

// L: izvedene klase moraju poštovati isti princip: null znači uspjeh, a tekst opisuje grešku.
public abstract class PraviloLozinke
{
    public abstract string? Provjeri(string lozinka);
}
