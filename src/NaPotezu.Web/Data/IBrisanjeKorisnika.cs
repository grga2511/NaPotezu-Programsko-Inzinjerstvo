namespace NaPotezu.Web.Data;
// I: za brisanje koristimo zasebno malo sučelje, bez ovisnosti o ostalim operacijama nad korisnicima.
public interface IBrisanjeKorisnika
{
    Task<bool> Obrisi(int id);
}
