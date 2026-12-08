using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

public static class PocetniPodaci
{
    public static void Napuni(NaPotezuDbContext db)
    {
        NapuniKorisnike(db);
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
}
