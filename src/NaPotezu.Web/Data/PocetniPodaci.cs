using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

public static class PocetniPodaci
{
    public static void Napuni(NaPotezuDbContext db, bool novaBaza = true)
    {
        if (novaBaza)
        {
            NapuniKorisnike(db);
        }

        NapuniDogadaje(db);
    }

    private static void NapuniKorisnike(NaPotezuDbContext db)
    {
        if (db.Korisnici.Any())
        {
            return;
        }

        db.Korisnici.AddRange(
            new Korisnik { Ime = "Igrac", Email = "demo@napotezu.hr", Lozinka = "Igra123!" },
            new Korisnik { Ime = "Ana", Email = "ana@napotezu.hr", Lozinka = "Igra123!" },
            new Korisnik { Ime = "Marko", Email = "marko@napotezu.hr", Lozinka = "Igra123!" },
            new Korisnik { Ime = "Iva", Email = "iva@napotezu.hr", Lozinka = "Igra123!" }
        );

        db.SaveChanges();
    }

    private static void NapuniDogadaje(NaPotezuDbContext db)
    {
        if (db.Dogadaji.Any())
        {
            return;
        }

        var demo = PronadiKorisnika(db, "demo@napotezu.hr");
        var ana = PronadiKorisnika(db, "ana@napotezu.hr");
        var marko = PronadiKorisnika(db, "marko@napotezu.hr");

        if (demo == null || ana == null || marko == null)
        {
            return;
        }

        db.Dogadaji.AddRange(
            new Dogadaj
            {
                Naziv = "Večer Catana",
                Igra = "Catan",
                Lokacija = "Igraonica 1",
                Termin = SljedeciDan(DayOfWeek.Thursday).AddHours(18),
                Opis = "Opuštena partija Catana. Dobrodošli su i početnici.",
                BrojIgraca = 3,
                MaxIgraca = 4,
                OrganizatorId = demo.Id
            },
            new Dogadaj
            {
                Naziv = "Prijateljski šah",
                Igra = "Šah",
                Lokacija = "Igraonica 2",
                Termin = SljedeciDan(DayOfWeek.Friday).AddHours(17),
                Opis = "Prijateljske partije šaha za sve razine iskustva.",
                BrojIgraca = 6,
                MaxIgraca = 8,
                OrganizatorId = ana.Id
            },
            new Dogadaj
            {
                Naziv = "Uno druženje",
                Igra = "Uno",
                Lokacija = "Igraonica 1",
                Termin = SljedeciDan(DayOfWeek.Saturday).AddHours(19),
                Opis = "Druženje uz Uno. Ovaj ogledni događaj već je popunjen.",
                BrojIgraca = 4,
                MaxIgraca = 4,
                OrganizatorId = marko.Id
            }
        );

        db.SaveChanges();
    }

    private static Korisnik? PronadiKorisnika(NaPotezuDbContext db, string email)
    {
        return db.Korisnici.FirstOrDefault(k => k.Email == email);
    }

    private static DateTime SljedeciDan(DayOfWeek dan)
    {
        var datum = DateTime.Today.AddDays(1);
        while (datum.DayOfWeek != dan)
        {
            datum = datum.AddDays(1);
        }

        return datum;
    }
}
