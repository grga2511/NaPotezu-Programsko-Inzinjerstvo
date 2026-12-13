using NaPotezu.Web.Data;
using NaPotezu.Web.Data.Filtri;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services;
using NaPotezu.Web.Services.Filtri;
using NaPotezu.Web.Services.Pravila;

namespace NaPotezu.SolidProvjere;

public static class ProvjereFiltra
{
    // Isti izvori i pravila koje aplikacija registrira u RegistracijaRacuna.
    private static IzvorFiltra[] Izvori()
    {
        return new IzvorFiltra[]
        {
            new IzvorFiltraLokacije(),
            new IzvorFiltraIgre(),
            new IzvorFiltraOdDatuma(),
            new IzvorFiltraDoDatuma()
        };
    }

    private static ProvjeraFiltra Provjera()
    {
        PraviloFiltra[] pravila = { new PraviloRasponaDatuma(), new PraviloDuljineFiltra() };
        return new ProvjeraFiltra(pravila);
    }

    private static void Provjeri(bool uvjet, string opis)
    {
        ProvjereServisa.Provjeri(uvjet, opis);
    }

    // Iste provjere prolaze i nad testnim popisom i nad stvarnim SQLiteom.
    public static async Task Pokreni(IFiltriranjeDogadaja spremiste)
    {
        var servis = new FiltriranjeDogadajaService(spremiste, Izvori(), Provjera());

        DateTime cetvrtak = TestnoFiltriranje.SljedeciDan(DayOfWeek.Thursday);
        DateTime petak = TestnoFiltriranje.SljedeciDan(DayOfWeek.Friday);
        DateTime subota = TestnoFiltriranje.SljedeciDan(DayOfWeek.Saturday);
        DateTime prvi = new[] { cetvrtak, petak, subota }.Min();
        DateTime zadnji = new[] { cetvrtak, petak, subota }.Max();

        // Prazan kompozit ne sužava ništa.
        var svi = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti(null, null, null, null));
        Provjeri(svi.Greska == null, "Prazni kriteriji ne daju grešku");
        Provjeri(svi.BrojKriterija == 0, "Prazni kriteriji ne stvaraju nijedan filtar");
        Provjeri(svi.Dogadaji.Count == 3, "Bez kriterija vidimo sve događaje");
        Provjeri(svi.Ogranicenje == FiltriranjeDogadajaService.NajviseRezultata, "Ograničenje se vraća prema van");

        bool poredani = true;
        for (int i = 1; i < svi.Dogadaji.Count; i++)
        {
            if (svi.Dogadaji[i - 1].Termin > svi.Dogadaji[i].Termin)
            {
                poredani = false;
            }
        }
        Provjeri(poredani, "Rezultati su poredani po terminu");
        Provjeri(svi.Dogadaji.All(d => d.Organizator.Length > 0), "Ime organizatora je popunjeno");

        // Filtar lokacije.
        var lokacija1 = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti("Igraonica 1", null, null, null));
        Provjeri(lokacija1.Dogadaji.Count == 2, "Lokacija sužava popis");
        Provjeri(lokacija1.BrojKriterija == 1, "Jedan kriterij daje jedan filtar");
        Provjeri(lokacija1.Dogadaji.All(d => d.Lokacija == "Igraonica 1"), "Svi rezultati su s tražene lokacije");

        var mala = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti("igraonica 1", null, null, null));
        Provjeri(mala.Dogadaji.Count == 2, "Mala slova daju iste rezultate");
        var velika = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti("IGRAONICA 1", null, null, null));
        Provjeri(velika.Dogadaji.Count == 2, "Velika slova daju iste rezultate");
        var razmaci = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti("  Igraonica 1  ", null, null, null));
        Provjeri(razmaci.Dogadaji.Count == 2, "Suvišni razmaci se zanemaruju");

        var dio = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti("igraonica", null, null, null));
        Provjeri(dio.Dogadaji.Count == 3, "Djelomična lokacija pronalazi sve");

        var lokacija2 = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti("Igraonica 2", null, null, null));
        Provjeri(lokacija2.Dogadaji.Count == 1, "Druga lokacija ima jedan događaj");

        var nemaLokacije = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti("Zagreb", null, null, null));
        Provjeri(nemaLokacije.Dogadaji.Count == 0, "Nepostojeća lokacija ne daje rezultate");
        Provjeri(nemaLokacije.Greska == null, "Prazan rezultat nije greška");

        // Posto i podvlaka su obični znakovi, a ne zamjenski znakovi upita.
        var posto = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti("%", null, null, null));
        Provjeri(posto.Dogadaji.Count == 0, "Znak % ne prolazi kao zamjenski znak");
        var podvlaka = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti("_", null, null, null));
        Provjeri(podvlaka.Dogadaji.Count == 0, "Znak _ ne prolazi kao zamjenski znak");

        // Filtar igre.
        var catan = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti(null, "Catan", null, null));
        Provjeri(catan.Dogadaji.Count == 1, "Igra sužava popis");
        Provjeri(catan.Dogadaji[0].Igra == "Catan", "Pronađena je tražena igra");
        var uno = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti(null, "uno", null, null));
        Provjeri(uno.Dogadaji.Count == 1, "Igra se traži bez obzira na velika slova");
        var dioIgre = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti(null, "ah", null, null));
        Provjeri(dioIgre.Dogadaji.Count == 1, "Dio naziva igre pronalazi događaj");

        // Kompozit spaja kriterije s I, ne s ILI.
        var oba = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti("Igraonica 1", "Catan", null, null));
        Provjeri(oba.BrojKriterija == 2, "Dva kriterija daju dva filtra");
        Provjeri(oba.Dogadaji.Count == 1, "Lokacija i igra zajedno dodatno sužavaju");

        var nespojivo = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti("Igraonica 2", "Catan", null, null));
        Provjeri(nespojivo.Dogadaji.Count == 0, "Kriteriji se spajaju s I, pa nespojiv par ne daje rezultat");

        // Filtar razdoblja. Svaki dan ima točno jedan događaj.
        var naCetvrtak = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti(null, null, cetvrtak, cetvrtak));
        Provjeri(naCetvrtak.Dogadaji.Count == 1, "Jedan dan razdoblja daje jedan događaj");
        Provjeri(naCetvrtak.Dogadaji[0].Igra == "Catan", "Razdoblje pronalazi događaj tog dana");
        Provjeri(naCetvrtak.BrojKriterija == 2, "Od i do daju dva filtra");

        var naPetak = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti(null, null, petak, petak));
        Provjeri(naPetak.Dogadaji.Count == 1, "Večernji događaj ulazi u razdoblje istog dana");

        var naSubotu = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti(null, null, subota, subota));
        Provjeri(naSubotu.Dogadaji.Count == 1, "Posljednji dan razdoblja je uključen");

        var cijeliRaspon = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti(null, null, prvi, zadnji));
        Provjeri(cijeliRaspon.Dogadaji.Count == 3, "Široko razdoblje obuhvaća sve događaje");

        var samoOd = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti(null, null, prvi, null));
        Provjeri(samoOd.Dogadaji.Count == 3, "Samo početak razdoblja ne odbacuje ništa");
        Provjeri(samoOd.BrojKriterija == 1, "Samo početak daje jedan filtar");

        var prekasno = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti(null, null, zadnji.AddDays(1), null));
        Provjeri(prekasno.Dogadaji.Count == 0, "Razdoblje nakon svih događaja ne daje rezultate");
        var prerano = await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti(null, null, null, prvi.AddDays(-1)));
        Provjeri(prerano.Dogadaji.Count == 0, "Razdoblje prije svih događaja ne daje rezultate");

        // Sva tri kriterija zajedno.
        var sve = await servis.Filtriraj(
            FiltriranjeDogadajaService.Ocisti("Igraonica 1", "Catan", cetvrtak, cetvrtak));
        Provjeri(sve.BrojKriterija == 4, "Sva četiri polja daju četiri filtra");
        Provjeri(sve.Dogadaji.Count == 1, "Lokacija, igra i razdoblje zajedno pronalaze događaj");

        // Pravila odbijaju neispravne kriterije prije dodira s bazom.
        var obrnuto = await servis.Filtriraj(
            FiltriranjeDogadajaService.Ocisti(null, null, zadnji, prvi.AddDays(-1)));
        Provjeri(obrnuto.Greska != null, "Obrnuto razdoblje daje grešku");
        Provjeri(obrnuto.Dogadaji.Count == 0, "Greška ne vraća rezultate");

        var dugaLokacija = await servis.Filtriraj(
            FiltriranjeDogadajaService.Ocisti(new string('a', 151), null, null, null));
        Provjeri(dugaLokacija.Greska != null, "Predugačka lokacija daje grešku");

        var dugaIgra = await servis.Filtriraj(
            FiltriranjeDogadajaService.Ocisti(null, new string('a', 101), null, null));
        Provjeri(dugaIgra.Greska != null, "Predugačak naziv igre daje grešku");

        var granicna = await servis.Filtriraj(
            FiltriranjeDogadajaService.Ocisti(new string('a', 150), new string('a', 100), null, null));
        Provjeri(granicna.Greska == null, "Granične duljine su dopuštene");

        // O: izvor koji nije dio aplikacije radi kroz isti servis i istog graditelja.
        var prosireniIzvori = Izvori().Concat(new IzvorFiltra[] { new IzvorFiltraPopunjenosti() });
        var prosireniServis = new FiltriranjeDogadajaService(spremiste, prosireniIzvori, Provjera());
        var slobodni = await prosireniServis.Filtriraj(FiltriranjeDogadajaService.Ocisti("slobodno", null, null, null));
        Provjeri(slobodni.BrojKriterija == 2, "Novi izvor se uključuje bez izmjene graditelja");
        Provjeri(slobodni.Dogadaji.Count == 0, "Novi filtar stvarno sudjeluje u upitu");

        // O: novo pravilo proširuje provjeru bez izmjene klase ProvjeraFiltra.
        PraviloFiltra[] strozaPravila =
        {
            new PraviloRasponaDatuma(), new PraviloDuljineFiltra(), new PraviloObaveznogKriterija()
        };
        var strogiServis = new FiltriranjeDogadajaService(
            spremiste, Izvori(), new ProvjeraFiltra(strozaPravila));
        Provjeri((await servis.Filtriraj(FiltriranjeDogadajaService.Ocisti(null, null, null, null))).Greska == null,
            "Osnovna konfiguracija dopušta prazan filtar");
        Provjeri((await strogiServis.Filtriraj(FiltriranjeDogadajaService.Ocisti(null, null, null, null))).Greska != null,
            "Novo pravilo proširuje postojeći servis bez izmjene njegove klase");
        Provjeri((await strogiServis.Filtriraj(FiltriranjeDogadajaService.Ocisti("Igraonica 1", null, null, null))).Greska == null,
            "Strože pravilo propušta ispunjen kriterij");
    }

    // Provjere obrazaca koje ne trebaju spremište.
    public static Task ProvjeriObrasce()
    {
        List<Dogadaj> popis = new List<Dogadaj>
        {
            new Dogadaj { Id = 1, Igra = "Catan", Lokacija = "Igraonica 1", BrojIgraca = 3, MaxIgraca = 4 },
            new Dogadaj { Id = 2, Igra = "Uno", Lokacija = "Igraonica 1", BrojIgraca = 4, MaxIgraca = 4 },
            new Dogadaj { Id = 3, Igra = "Catan", Lokacija = "Igraonica 2", BrojIgraca = 1, MaxIgraca = 6 }
        };

        int Broji(FiltarDogadaja filtar)
        {
            return filtar.Primijeni(popis.AsQueryable()).Count();
        }

        // OBRAZAC Builder: graditelj sastavlja filtar korak po korak.
        var prazan = new GraditeljFiltra();
        Provjeri(prazan.Broj == 0, "Novi graditelj nema nijedan dio");
        Provjeri(prazan.Dodaj(null).Broj == 0, "Graditelj preskače prazan dio");
        Provjeri(Broji(prazan.Izgradi()) == 3, "Prazan graditelj daje filtar koji ništa ne sužava");

        var jedan = new GraditeljFiltra().Dodaj(new FiltarLokacije("igraonica 1"));
        Provjeri(jedan.Broj == 1, "Graditelj broji dodani dio");
        Provjeri(Broji(jedan.Izgradi()) == 2, "Izgrađeni filtar sužava popis");

        var lancano = new GraditeljFiltra()
            .Dodaj(new FiltarLokacije("igraonica 1"))
            .Dodaj(new FiltarIgre("catan"));
        Provjeri(lancano.Broj == 2, "Graditelj se može lančano pozivati");
        Provjeri(Broji(lancano.Izgradi()) == 1, "Dva dijela zajedno sužavaju popis");

        var saPraznima = new GraditeljFiltra()
            .Dodaj(null)
            .Dodaj(new FiltarIgre("catan"))
            .Dodaj(null);
        Provjeri(saPraznima.Broj == 1, "Prazni dijelovi ne ulaze u filtar");
        Provjeri(Broji(saPraznima.Izgradi()) == 2, "Filtar s praznim dijelovima radi ispravno");

        // OBRAZAC Composite: kompozit se koristi jednako kao pojedinačni filtar.
        var list = new FiltarLokacije("igraonica 1");
        var kompozit = new KompozitniFiltar(new FiltarDogadaja[] { list });
        Provjeri(Broji(list) == Broji(kompozit), "Kompozit s jednim djetetom radi kao to dijete");

        var prazanKompozit = new KompozitniFiltar(Array.Empty<FiltarDogadaja>());
        Provjeri(prazanKompozit.Broj == 0, "Prazan kompozit nema djece");
        Provjeri(Broji(prazanKompozit) == 3, "Prazan kompozit ne sužava popis");

        // Kompozit unutar kompozita ponaša se kao obični list.
        var unutarnji = new KompozitniFiltar(new FiltarDogadaja[] { new FiltarLokacije("igraonica 1") });
        var vanjski = new KompozitniFiltar(new FiltarDogadaja[] { unutarnji, new FiltarIgre("catan") });
        Provjeri(Broji(vanjski) == 1, "Kompozit prihvaća kompozit kao dijete");

        var duboki = new KompozitniFiltar(new FiltarDogadaja[] { vanjski });
        Provjeri(Broji(duboki) == Broji(vanjski), "Dodatna razina kompozita ne mijenja rezultat");

        // OBRAZAC Strategy: svaki filtar je zamjenjiv algoritam iza istog baznog tipa.
        FiltarDogadaja[] strategije =
        {
            new FiltarLokacije("igraonica 1"),
            new FiltarIgre("catan"),
            new FiltarPopunjenosti()
        };
        foreach (FiltarDogadaja strategija in strategije)
        {
            Provjeri(Broji(strategija) <= 3, "Strategija samo sužava popis, nikad ga ne proširuje");
            Provjeri(Broji(strategija) == Broji(strategija), "Strategija daje ponovljiv rezultat");
        }
        Provjeri(Broji(new FiltarPopunjenosti()) == 2, "Testna strategija radi kroz isti bazni tip");

        // OBRAZAC Factory Method: izvor odlučuje stvara li se filtar i koji.
        KriterijFiltra prazniKriterij = new KriterijFiltra();
        Provjeri(new IzvorFiltraLokacije().Stvori(prazniKriterij) == null, "Prazna lokacija ne stvara filtar");
        Provjeri(new IzvorFiltraIgre().Stvori(prazniKriterij) == null, "Prazna igra ne stvara filtar");
        Provjeri(new IzvorFiltraOdDatuma().Stvori(prazniKriterij) == null, "Prazan početak ne stvara filtar");
        Provjeri(new IzvorFiltraDoDatuma().Stvori(prazniKriterij) == null, "Prazan kraj ne stvara filtar");

        KriterijFiltra puniKriterij = new KriterijFiltra
        {
            Lokacija = "igraonica 1",
            Igra = "catan",
            Od = new DateTime(2026, 1, 1),
            Do = new DateTime(2026, 1, 31)
        };
        Provjeri(new IzvorFiltraLokacije().Stvori(puniKriterij) is FiltarLokacije, "Izvor lokacije stvara filtar lokacije");
        Provjeri(new IzvorFiltraIgre().Stvori(puniKriterij) is FiltarIgre, "Izvor igre stvara filtar igre");
        Provjeri(new IzvorFiltraOdDatuma().Stvori(puniKriterij) is FiltarOdDatuma, "Izvor početka stvara filtar početka");
        Provjeri(new IzvorFiltraDoDatuma().Stvori(puniKriterij) is FiltarDoDatuma, "Izvor kraja stvara filtar kraja");

        var izSvih = new GraditeljFiltra().DodajIz(Izvori(), puniKriterij);
        Provjeri(izSvih.Broj == 4, "Graditelj skuplja dijelove od svih izvora");
        var izPraznih = new GraditeljFiltra().DodajIz(Izvori(), prazniKriterij);
        Provjeri(izPraznih.Broj == 0, "Prazni kriteriji ne daju nijedan dio");

        // Pravila filtra.
        Provjeri(new PraviloRasponaDatuma().Provjeri(prazniKriterij) == null, "Prazno razdoblje je ispravno");
        Provjeri(new PraviloRasponaDatuma().Provjeri(puniKriterij) == null, "Ispravno razdoblje prolazi");
        KriterijFiltra isti = new KriterijFiltra { Od = new DateTime(2026, 5, 5), Do = new DateTime(2026, 5, 5) };
        Provjeri(new PraviloRasponaDatuma().Provjeri(isti) == null, "Isti datum početka i kraja je dopušten");
        KriterijFiltra obrnut = new KriterijFiltra { Od = new DateTime(2026, 5, 6), Do = new DateTime(2026, 5, 5) };
        Provjeri(new PraviloRasponaDatuma().Provjeri(obrnut) != null, "Obrnuto razdoblje vraća poruku greške");
        KriterijFiltra samoKraj = new KriterijFiltra { Do = new DateTime(2026, 5, 5) };
        Provjeri(new PraviloRasponaDatuma().Provjeri(samoKraj) == null, "Samo kraj razdoblja je ispravan");

        Provjeri(new PraviloDuljineFiltra().Provjeri(puniKriterij) == null, "Kratki kriteriji prolaze");
        Provjeri(new PraviloDuljineFiltra().Provjeri(
            new KriterijFiltra { Lokacija = new string('a', 150) }) == null, "Lokacija od 150 znakova prolazi");
        Provjeri(new PraviloDuljineFiltra().Provjeri(
            new KriterijFiltra { Lokacija = new string('a', 151) }) != null, "Lokacija od 151 znaka se odbija");
        Provjeri(new PraviloDuljineFiltra().Provjeri(
            new KriterijFiltra { Igra = new string('a', 100) }) == null, "Igra od 100 znakova prolazi");
        Provjeri(new PraviloDuljineFiltra().Provjeri(
            new KriterijFiltra { Igra = new string('a', 101) }) != null, "Igra od 101 znaka se odbija");

        // L: sva pravila poštuju isti ugovor i rade kroz bazni tip.
        PraviloFiltra[] svaPravila =
        {
            new PraviloRasponaDatuma(), new PraviloDuljineFiltra(), new PraviloObaveznogKriterija()
        };
        foreach (PraviloFiltra pravilo in svaPravila)
        {
            Provjeri(pravilo.Provjeri(puniKriterij) == null, "Pravilo prihvaća ispravne kriterije");
            Provjeri(pravilo.Provjeri(prazniKriterij) == pravilo.Provjeri(prazniKriterij),
                "Pravilo daje ponovljiv rezultat");
        }

        // Čišćenje kriterija.
        KriterijFiltra ociscen = FiltriranjeDogadajaService.Ocisti("  Igraonica 1 ", " CATAN ", null, null);
        Provjeri(ociscen.Lokacija == "igraonica 1", "Lokacija se čisti i spušta u mala slova");
        Provjeri(ociscen.Igra == "catan", "Igra se čisti i spušta u mala slova");
        KriterijFiltra prazniOciscen = FiltriranjeDogadajaService.Ocisti(null, "   ", null, null);
        Provjeri(prazniOciscen.Lokacija.Length == 0, "Null lokacija postaje prazan tekst");
        Provjeri(prazniOciscen.Igra.Length == 0, "Sami razmaci postaju prazan tekst");

        return Task.CompletedTask;
    }
}
