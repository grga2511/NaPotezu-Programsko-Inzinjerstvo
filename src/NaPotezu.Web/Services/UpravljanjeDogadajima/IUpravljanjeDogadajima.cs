using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public interface IUpravljanjeDogadajima
{
    Task<PopisDogadajaModel> Popis(IReadOnlyCollection<int> prijave, int korisnikId);
    Task<string?> Pokreni(int id, int korisnikId);
    Task<string?> Zatvori(int id, int korisnikId);
    Task<EventModel?> Detalji(int id, IReadOnlyCollection<int> prijave, int korisnikId);
    Task<Dogadaj?> Pronadi(int id);
    Task<bool> Postoji(int id);
    DogadajFormModel NoviObrazac();
    Task<int> Stvori(DogadajFormModel model, int korisnikId);
    Task<RezultatUredivanja> ObrazacZaUredivanje(int id, int korisnikId);
    Task<RezultatUredivanja> Uredi(DogadajUredivanjeModel model, int korisnikId, bool unosIspravan);
}
