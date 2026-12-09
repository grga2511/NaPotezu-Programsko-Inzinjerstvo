using Microsoft.Extensions.Caching.Memory;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services;
using NaPotezu.Web.Services.Pravila;

namespace NaPotezu.SolidProvjere;

public static class ProvjereServisa
{
    public static async Task Pokreni(ICitanjeKorisnika citanje,
        ISpremanjeKorisnika spremanje, IBrisanjeKorisnika brisanje)
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        PraviloLozinke[] pravila = { new PraviloDuljine(), new PraviloSlovaIBroja() };
        var provjera = new ProvjeraLozinke(pravila);
        var profil = new ProfilService(citanje, spremanje);
        var lozinke = new PromjenaLozinkeService(citanje, spremanje, provjera, cache);
        var racuni = new BrisanjeRacunaService(citanje, brisanje, cache);

        Provjeri(await profil.Dohvati(999) == null, "Nepostojeći profil vraća null");
        Provjeri((await profil.Dohvati(2))?.Ime == "Ana", "Dohvat profila kroz sučelje");
        var model = new ProfilModel { Ime = " ", Email = "ana@napotezu.hr" };
        Provjeri(await profil.Spremi(2, model) != null, "Prazno ime se odbija");
        model.Ime = "Ana Nova";
        model.Email = "nije-email";
        Provjeri(await profil.Spremi(2, model) != null, "Neispravan e-mail se odbija");
        model.Email = "DEMO@NAPOTEZU.HR";
        Provjeri(await profil.Spremi(2, model) != null, "Tuđi e-mail se odbija");
        model.Email = "ANA.NOVA@NAPOTEZU.HR";
        Provjeri(await profil.Spremi(2, model) == null, "Profil se sprema");
        Provjeri((await citanje.Dohvati(2))?.Email == "ana.nova@napotezu.hr", "E-mail se normalizira");
        Provjeri((await citanje.Dohvati(1))?.Ime == "Igrac", "Drugi račun se ne mijenja");

        Provjeri(await lozinke.Promijeni(2, "kriva", "Nova12345!") != null, "Provjera trenutačne lozinke");
        Provjeri(await lozinke.Promijeni(2, "Igra123!", "abc") != null, "Pravilo duljine");
        Provjeri(await lozinke.Promijeni(2, "Igra123!", "abcdefgh") != null, "Nedostajući broj se odbija");
        Provjeri(await lozinke.Promijeni(2, "Igra123!", "12345678") != null, "Nedostajuće slovo se odbija");
        Provjeri(await lozinke.Promijeni(2, "Igra123!", "Igra123!") != null, "Nova mora biti drugačija");
        cache.Set("prijava-2", "stara-oznaka");
        Provjeri(await lozinke.Promijeni(2, "Igra123!", "Nova12345!") == null, "Promjena lozinke uspijeva");
        Provjeri((await citanje.Dohvati(2))?.Lozinka == "Nova12345!", "Lozinka je spremljena");
        Provjeri(cache.Get<string>("prijava-2") == null, "Stare prijave se poništavaju");
        Provjeri(await lozinke.Promijeni(2, "Igra123!", "JosNova123!") != null, "Stara lozinka ne vrijedi");

        // Isti servis i ista petlja rade i s pravilom koje nije dio aplikacije.
        PraviloLozinke[] prosirena = { new PraviloDuljine(), new PraviloSlovaIBroja(), new PraviloBezRazmaka() };
        var dodatnaProvjera = new ProvjeraLozinke(prosirena);
        var prosireniServis = new PromjenaLozinkeService(citanje, spremanje, dodatnaProvjera, cache);
        Provjeri(provjera.Provjeri("Nova 12345!") == null, "Osnovna konfiguracija dopušta razmak");
        Provjeri(await prosireniServis.Promijeni(2, "Nova12345!", "Nova 12345!") != null,
            "Novo pravilo proširuje postojeći servis bez izmjene njegove klase");
        Provjeri((await citanje.Dohvati(2))?.Lozinka == "Nova12345!", "Odbijena promjena ne piše u bazu");

        Provjeri(await racuni.Obrisi(2, "Nova12345!", false) != null, "Brisanje traži potvrdu");
        Provjeri(await racuni.Obrisi(2, "kriva", true) != null, "Brisanje traži ispravnu lozinku");
        cache.Set("prijava-2", "nova-oznaka");
        Provjeri(await racuni.Obrisi(2, "Nova12345!", true) == null, "Brisanje uspijeva");
        Provjeri(await citanje.Dohvati(2) == null, "Obrisani račun ne postoji");
        Provjeri(cache.Get<string>("prijava-2") == null, "Brisanje poništava prijave");
        Provjeri(await citanje.Dohvati(1) != null, "Drugi račun ostaje");
        Provjeri(!await spremanje.SpremiProfil(2, "Vraćen", "vracen@napotezu.hr"), "Spremanje ne oživljava račun");
        Provjeri(!await spremanje.SpremiLozinku(2, "Vracena123!"), "Lozinka se ne sprema nepostojećem računu");
        Provjeri(!await brisanje.Obrisi(2), "Ponovljeno brisanje vraća false");
    }

    public static int Broj { get; private set; }

    public static void Provjeri(bool uvjet, string opis)
    {
        if (!uvjet)
        {
            throw new Exception("NEUSPJEH: " + opis);
        }
        Broj++;
        Console.WriteLine("OK: " + opis);
    }
}
