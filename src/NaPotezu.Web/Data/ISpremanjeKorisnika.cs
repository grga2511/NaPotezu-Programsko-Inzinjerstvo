namespace NaPotezu.Web.Data;
// I: ovo sučelje izlaže samo operacije spremanja, bez metoda za čitanje ili brisanje.
public interface ISpremanjeKorisnika
{
    Task<bool> SpremiProfil(int id, string ime, string email);
    Task<bool> SpremiLozinku(int id, string lozinka);
}
