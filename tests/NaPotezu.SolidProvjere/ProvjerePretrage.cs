using NaPotezu.Web.Data;
using NaPotezu.Web.Data.Pretraga;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services;
using NaPotezu.Web.Services.Pravila;

namespace NaPotezu.SolidProvjere;

// Provjere korisničkog slučaja "pretraga drugih korisnika".
// Pretraga samo čita, pa ove provjere ne mijenjaju podatke i mogu se pokrenuti bilo kad.
public static class ProvjerePretrage
{
    public static async Task Pokreni(IPretragaKorisnika pretraga)
    {
        // I: pretraga dobiva samo sučelje za traženje, bez spremanja i brisanja.
        PraviloPretrage[] pravila = { new PraviloDuljineUpita() };
        var trazilica = new PretragaKorisnikaService(pretraga, new ProvjeraUpita(pravila));

        RezultatPretrage nalaz = await trazilica.Pretrazi(1, "");
        ProvjereServisa.Provjeri(nalaz.Greska != null, "Prazan upit se odbija");
        ProvjereServisa.Provjeri(nalaz.Korisnici.Count == 0, "Odbijeni upit ne daje rezultate");
        ProvjereServisa.Provjeri((await trazilica.Pretrazi(1, " a ")).Greska != null,
            "Prekratak upit se odbija");
        ProvjereServisa.Provjeri((await trazilica.Pretrazi(1, null)).Greska != null,
            "Upit koji nedostaje se odbija");

        nalaz = await trazilica.Pretrazi(1, "ana");
        ProvjereServisa.Provjeri(nalaz.Greska == null, "Pretraga po imenu uspijeva");
        ProvjereServisa.Provjeri(nalaz.Korisnici.Count == 1, "Pronađen je jedan korisnik");
        ProvjereServisa.Provjeri(nalaz.Korisnici[0].Ime == "Ana", "Pronađen je traženi korisnik");

        nalaz = await trazilica.Pretrazi(1, "  ANA@NAPOTEZU.HR  ");
        ProvjereServisa.Provjeri(nalaz.Greska == null, "Pretraga po e-mailu uspijeva");
        ProvjereServisa.Provjeri(nalaz.Korisnici.Count == 1,
            "Velika i mala slova ne utječu na pretragu");
        ProvjereServisa.Provjeri(nalaz.Upit == "ANA@NAPOTEZU.HR",
            "Očišćeni upit vraća se za prikaz");

        nalaz = await trazilica.Pretrazi(1, "nepostojeci");
        ProvjereServisa.Provjeri(nalaz.Greska == null, "Pretraga bez pogotka nije greška");
        ProvjereServisa.Provjeri(nalaz.Korisnici.Count == 0, "Nepostojeći korisnik se ne nalazi");

        // Znakovi "%" i "_" posebni su u SQL-u. Smiju se tražiti doslovno, kao obični znakovi.
        nalaz = await trazilica.Pretrazi(1, "o%u");
        ProvjereServisa.Provjeri(nalaz.Greska == null, "Upit sa znakom % ne ruši pretragu");
        ProvjereServisa.Provjeri(nalaz.Korisnici.Count == 0, "Znak % se traži doslovno");
        nalaz = await trazilica.Pretrazi(1, "ma_ko");
        ProvjereServisa.Provjeri(nalaz.Greska == null, "Upit sa znakom _ ne ruši pretragu");
        ProvjereServisa.Provjeri(nalaz.Korisnici.Count == 0, "Znak _ se traži doslovno");

        nalaz = await trazilica.Pretrazi(2, "Ana");
        ProvjereServisa.Provjeri(nalaz.Greska == null, "Pretraga radi i za vlastiti račun");
        ProvjereServisa.Provjeri(nalaz.Korisnici.Count == 0, "Korisnik ne nalazi samoga sebe");

        // Djelomičan pojam nalazi više korisnika, poredane po imenu.
        nalaz = await trazilica.Pretrazi(1, "napotezu");
        ProvjereServisa.Provjeri(nalaz.Korisnici.Count == 3, "Djelomičan pojam nalazi više korisnika");
        ProvjereServisa.Provjeri(nalaz.Korisnici[0].Ime == "Ana", "Rezultati su poredani po imenu");
        ProvjereServisa.Provjeri(nalaz.Ogranicenje == PretragaKorisnikaService.NajviseRezultata,
            "Rezultat nosi ograničenje broja pogodaka");

        // O: isti servis i ista petlja rade s pravilom upita koje nije dio aplikacije.
        PraviloPretrage[] prosirena = { new PraviloDuljineUpita(), new PraviloBezSamihBrojeva() };
        var prosirenaTrazilica = new PretragaKorisnikaService(
            pretraga, new ProvjeraUpita(prosirena));
        ProvjereServisa.Provjeri((await trazilica.Pretrazi(1, "12345")).Greska == null,
            "Osnovna konfiguracija dopušta upit od samih brojeva");
        ProvjereServisa.Provjeri((await prosirenaTrazilica.Pretrazi(1, "12345")).Greska != null,
            "Novo pravilo upita proširuje postojeći servis bez izmjene njegove klase");
    }

    // O: po čemu se traži određuju polja pretrage, a ne kod spremišta ili servisa.
    public static async Task ProvjeriPolja()
    {
        var provjera = new ProvjeraUpita(new PraviloPretrage[] { new PraviloDuljineUpita() });
        PoljePretrage[] samoIme = { new PoljeImena() };
        PoljePretrage[] obaPolja = { new PoljeImena(), new PoljeEmaila() };

        var trazilicaSamoIme = new PretragaKorisnikaService(new TestnaPretraga(samoIme), provjera);
        var trazilicaObaPolja = new PretragaKorisnikaService(new TestnaPretraga(obaPolja), provjera);

        ProvjereServisa.Provjeri(
            (await trazilicaSamoIme.Pretrazi(1, "ana@napotezu.hr")).Korisnici.Count == 0,
            "Bez polja e-maila pretraga po e-mailu ne nalazi nikoga");
        ProvjereServisa.Provjeri(
            (await trazilicaObaPolja.Pretrazi(1, "ana@napotezu.hr")).Korisnici.Count == 1,
            "Dodavanje polja e-maila proširuje pretragu bez izmjene servisa");
        ProvjereServisa.Provjeri(
            (await trazilicaSamoIme.Pretrazi(1, "ana")).Korisnici.Count == 1,
            "Smanjeni skup polja i dalje traži po imenu");
    }
}
