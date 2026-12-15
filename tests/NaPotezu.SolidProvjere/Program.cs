using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NaPotezu.SolidProvjere;
using NaPotezu.Web.Data;
using NaPotezu.Web.Data.Pretraga;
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

// Pretraga ima vlastitu testnu bazu, pa ne ovisi o provjerama koje mijenjaju račune.
PoljePretrage[] polja = { new PoljeImena(), new PoljeEmaila() };
await ProvjerePretrage.Pokreni(new TestnaPretraga(polja));
await ProvjerePretrage.ProvjeriPolja();

// Filtriranje događaja ima vlastito testno spremište, iz istog razloga.
await ProvjereFiltra.Pokreni(new TestnoFiltriranje());
await ProvjereFiltra.ProvjeriObrasce();

// D i L: isti servisi rade s testnom implementacijom sučelja i sa stvarnim SQLiteom.
var testnaBaza = new TestnaBaza();
await ProvjereServisa.Pokreni(testnaBaza, testnaBaza, testnaBaza);

using var veza = new SqliteConnection("Data Source=:memory:");
await veza.OpenAsync();
var opcije = new DbContextOptionsBuilder<NaPotezuDbContext>().UseSqlite(veza).Options;
using var db = new NaPotezuDbContext(opcije);
await db.Database.EnsureCreatedAsync();
PocetniPodaci.Napuni(db);

// D i L: iste provjere pretrage prolaze i nad stvarnim SQLiteom.
// Pokrećemo ih prije provjera računa, koje kasnije mijenjaju i brišu podatke.
await ProvjerePretrage.Pokreni(new PretragaKorisnikaBaza(db, polja));

// D i L: iste provjere filtriranja prolaze i nad stvarnim SQLiteom.
// Pokrećemo ih prije provjera računa, jer brisanje računa briše i njegove događaje.
await ProvjereFiltra.Pokreni(new DogadajiBaza(db));

var stvarnaBaza = new KorisniciBaza(db);
await ProvjereServisa.Pokreni(stvarnaBaza, stvarnaBaza, stvarnaBaza);

Console.WriteLine("Ukupno: " + ProvjereServisa.Broj + " uspješnih SOLID i servisnih provjera.");
