using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public class PrikazDogadaja
{
    public EventModel Prikazi(Dogadaj dogadaj, IReadOnlyCollection<int> prijave, int korisnikId)
    {
        var jeOrganizator = dogadaj.OrganizatorId == korisnikId;
        var uSesiji = prijave.Contains(dogadaj.Id);

        return new EventModel
        {
            Id = dogadaj.Id,
            Naziv = dogadaj.Naziv,
            Igra = dogadaj.Igra,
            Lokacija = dogadaj.Lokacija,
            Termin = dogadaj.Termin,
            Opis = dogadaj.Opis,
            BrojIgraca = dogadaj.BrojIgraca,
            MaxIgraca = dogadaj.MaxIgraca,
            Prijavljen = jeOrganizator || uSesiji,
            Organizator = dogadaj.Organizator?.Ime ?? "",
            JeOrganizator = jeOrganizator
        };
    }
}
