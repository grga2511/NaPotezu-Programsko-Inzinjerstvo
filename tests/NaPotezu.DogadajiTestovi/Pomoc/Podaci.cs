using NaPotezu.Web.Models;

namespace NaPotezu.DogadajiTestovi.Pomoc;

public static class Podaci
{
    public static Dogadaj NoviDogadaj(int id = 1, int organizatorId = 1, StatusDogadaja status = StatusDogadaja.Otvoren,
        int brojIgraca = 1, int maxIgraca = 4, DateTime? termin = null)
    {
        return new Dogadaj
        {
            Id = id,
            Naziv = "Večer Catana",
            Igra = "Catan",
            Lokacija = "Igraonica",
            Termin = termin ?? new DateTime(2027, 1, 15, 18, 0, 0),
            Opis = "Opis",
            OrganizatorId = organizatorId,
            Organizator = NoviKorisnik(organizatorId, "Organizator"),
            BrojIgraca = brojIgraca,
            MaxIgraca = maxIgraca,
            Status = status
        };
    }

    public static Korisnik NoviKorisnik(int id, string? ime = null, bool blokiran = false)
    {
        return new Korisnik
        {
            Id = id,
            Ime = ime ?? "Igrač " + id,
            Email = "igrac" + id + "@test.hr",
            Blokiran = blokiran
        };
    }

    public static SudionikDogadaja NoviSudionik(int dogadajId, int korisnikId, StatusSudionika status,
        Dogadaj? dogadaj = null, string? ime = null)
    {
        return new SudionikDogadaja
        {
            Id = dogadajId * 100 + korisnikId,
            DogadajId = dogadajId,
            Dogadaj = dogadaj,
            KorisnikId = korisnikId,
            Korisnik = NoviKorisnik(korisnikId, ime),
            Status = status
        };
    }
}
