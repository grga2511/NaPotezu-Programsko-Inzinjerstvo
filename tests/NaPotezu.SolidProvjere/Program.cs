using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NaPotezu.SolidProvjere;
using NaPotezu.Web.Data;
using NaPotezu.Web.Services.Pravila;

// L: različite izvedene klase poštuju isti ugovor i rade kroz bazni tip.
PraviloLozinke[] pravila = { new PraviloDuljine(), new PraviloSlovaIBroja(), new PraviloBezRazmaka() };
foreach (PraviloLozinke pravilo in pravila)
{
    ProvjereServisa.Provjeri(pravilo.Provjeri("Igra12345!") == null, "Pravilo prihvaća valjanu lozinku");
    ProvjereServisa.Provjeri(pravilo.Provjeri("") == pravilo.Provjeri(""), "Pravilo daje ponovljiv rezultat");
}
ProvjereServisa.Provjeri(new PraviloDuljine().Provjeri("kratko") != null, "Duljina vraća poruku greške");
ProvjereServisa.Provjeri(new PraviloSlovaIBroja().Provjeri("samoloslova") != null, "Slova i brojevi vraćaju poruku greške");

// D i L: isti servisi rade s testnom implementacijom sučelja i sa stvarnim SQLiteom.
var testnaBaza = new TestnaBaza();
await ProvjereServisa.Pokreni(testnaBaza, testnaBaza, testnaBaza);

using var veza = new SqliteConnection("Data Source=:memory:");
await veza.OpenAsync();
var opcije = new DbContextOptionsBuilder<NaPotezuDbContext>().UseSqlite(veza).Options;
using var db = new NaPotezuDbContext(opcije);
await db.Database.EnsureCreatedAsync();
PocetniPodaci.Napuni(db);
var stvarnaBaza = new KorisniciBaza(db);
await ProvjereServisa.Pokreni(stvarnaBaza, stvarnaBaza, stvarnaBaza);

Console.WriteLine("Ukupno: " + ProvjereServisa.Broj + " uspješnih SOLID i servisnih provjera.");
