using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace NaPotezu.Web.Data;

// Stari dodatak imao je jednu migraciju, a novi isti dio dijeli u tri koraka.
public static class UskladivanjeMigracija
{
    public static void Pokreni(NaPotezuDbContext db)
    {
        var primijenjene = db.Database.GetAppliedMigrations().ToList();
        string[] nove =
        {
            "20261214212605_PredmetiStrategy",
            "20261214212914_GrupeFacade",
            "20261214213002_MjereFactory"
        };

        // Nove i obične main baze normalno prolaze kroz Database.Migrate().
        if (!primijenjene.Contains("20261213204024_AdministracijaGrupe")) return;
        if (nove.All(primijenjene.Contains)) return;

        db.Database.OpenConnection();
        try
        {
            var veza = (SqliteConnection)db.Database.GetDbConnection();
            ProvjeriStaruStrukturu(veza);
            SpremiKopiju(veza);

            // Stupci i tablice već postoje. Usklađujemo samo evidenciju njihovih migracija.
            using var transakcija = veza.BeginTransaction();
            foreach (string migracija in nove)
            {
                using var naredba = veza.CreateCommand();
                naredba.Transaction = transakcija;
                naredba.CommandText = "INSERT OR IGNORE INTO __EFMigrationsHistory " +
                    "(MigrationId, ProductVersion) VALUES ($id, '8.0.11')";
                naredba.Parameters.AddWithValue("$id", migracija);
                naredba.ExecuteNonQuery();
            }
            transakcija.Commit();
        }
        finally
        {
            db.Database.CloseConnection();
        }
    }

    private static void ProvjeriStaruStrukturu(SqliteConnection veza)
    {
        var tablice = new Dictionary<string, string>
        {
            ["Korisnici"] = "Id,Ime,Email,Lozinka,Uloga,Blokiran",
            ["Dogadaji"] = "Id,Naziv,Igra,Lokacija,Termin,Opis,MaxIgraca,BrojIgraca,OrganizatorId",
            ["Predmeti"] = "Id,Naslov,Opis,Vrsta,Prioritet,Status,KreiranUtc,Napomena,AutorId,PrijavljeniKorisnikId,DodijeljenId",
            ["Grupe"] = "Id,Naziv,Opis,AdministratorId",
            ["ClanoviGrupa"] = "Id,GrupaId,KorisnikId",
            ["Pozivnice"] = "Id,GrupaId,KorisnikId,Status",
            ["ModeratorskeEvidencije"] = "Id,KorisnikId,ModeratorId,ImeKorisnika,Razlog,Vrsta,KreiranaUtc"
        };

        foreach (var tablica in tablice)
        {
            using var naredba = veza.CreateCommand();
            naredba.CommandText = "PRAGMA table_info(\"" + tablica.Key + "\")";
            using var rezultat = naredba.ExecuteReader();
            var stupci = new List<string>();
            while (rezultat.Read()) stupci.Add(rezultat.GetString(1));
            foreach (string stupac in tablica.Value.Split(','))
            {
                if (!stupci.Contains(stupac))
                    throw new InvalidOperationException("Stara baza nema očekivani stupac: " +
                        tablica.Key + "." + stupac + ". Evidencija migracija nije promijenjena.");
            }
        }

        using var provjera = veza.CreateCommand();
        provjera.CommandText = "PRAGMA foreign_key_check";
        using var veze = provjera.ExecuteReader();
        if (veze.Read()) throw new InvalidOperationException("Stara baza ima neispravne veze između zapisa.");
    }

    private static void SpremiKopiju(SqliteConnection veza)
    {
        string naziv = Path.GetFileNameWithoutExtension(veza.DataSource);
        string mapa = Path.GetDirectoryName(veza.DataSource)!;
        string putanja = Path.Combine(mapa, naziv + "-sigurnosna-" +
            DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff") + ".db");
        using var kopija = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = putanja
        }.ToString());
        kopija.Open();
        veza.BackupDatabase(kopija);
        Console.WriteLine("Sigurnosna kopija baze: " + putanja);
    }
}
