using NaPotezu.Web.Data;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public class UpravljanjeSudionicimaService : IUpravljanjeSudionicima
{
    public const string NemaDogadaja = "Događaj ne postoji.";
    public const string SamoOrganizator = "Samo organizator može upravljati sudionicima.";

    private readonly ICitanjeDogadaja _dogadaji;
    private readonly ISpremanjeDogadaja _mjesta;
    private readonly ICitanjeSudionika _sudionici;
    private readonly ISpremanjeSudionika _spremanje;
    private readonly ICitanjePrijatelja _prijatelji;
    private readonly ICitanjeKorisnika _korisnici;
    private readonly IPronalazakIgraca _pronalazak;
    private readonly ProvjeraPozivanja _provjera;

    public UpravljanjeSudionicimaService(
        ICitanjeDogadaja dogadaji,
        ISpremanjeDogadaja mjesta,
        ICitanjeSudionika sudionici,
        ISpremanjeSudionika spremanje,
        ICitanjePrijatelja prijatelji,
        ICitanjeKorisnika korisnici,
        IPronalazakIgraca pronalazak,
        ProvjeraPozivanja provjera)
    {
        _dogadaji = dogadaji;
        _mjesta = mjesta;
        _sudionici = sudionici;
        _spremanje = spremanje;
        _prijatelji = prijatelji;
        _korisnici = korisnici;
        _pronalazak = pronalazak;
        _provjera = provjera;
    }

    public async Task<SudioniciDogadajaModel> Pregled(int dogadajId, int korisnikId, string? upit)
    {
        var dogadaj = await _dogadaji.Dohvati(dogadajId);
        if (dogadaj == null)
        {
            return new SudioniciDogadajaModel { DogadajId = dogadajId };
        }

        var graditelj = new GraditeljPregledaDogadaja(dogadaj, korisnikId)
            .SaZapisima(await _sudionici.ZaDogadaj(dogadajId), korisnikId);

        if (graditelj.ZaOrganizatora)
        {
            graditelj
                .SaPrijateljima(await _prijatelji.Prijatelji(korisnikId))
                .SaPretragom(upit == null ? null : await _pronalazak.Pronadi(upit, korisnikId));
        }

        return graditelj.Izgradi();
    }

    public async Task<List<PozivnicaNaDogadaj>> MojePozivnice(int korisnikId)
    {
        var zapisi = await _sudionici.ZaKorisnika(korisnikId);
        return zapisi
            .Where(z => z.Status == StatusSudionika.Pozvan && z.Dogadaj?.Status == StatusDogadaja.Otvoren)
            .OrderBy(z => z.Dogadaj!.Termin)
            .Select(z => new PozivnicaNaDogadaj
            {
                DogadajId = z.DogadajId,
                Naziv = z.Dogadaj!.Naziv,
                Igra = z.Dogadaj.Igra,
                Termin = z.Dogadaj.Termin,
                Organizator = z.Dogadaj.Organizator?.Ime ?? ""
            })
            .ToList();
    }

    public async Task<string?> Pozovi(int dogadajId, int organizatorId, int pozvaniId)
    {
        var dogadaj = await _dogadaji.Dohvati(dogadajId);
        var zabrana = Zabrana(dogadaj, organizatorId);
        if (zabrana != null)
        {
            return zabrana;
        }

        var postojeci = await _sudionici.Dohvati(dogadajId, pozvaniId);
        var greska = _provjera.Provjeri(new PozivanjeSudionika
        {
            Dogadaj = dogadaj!,
            Pozvani = await _korisnici.Dohvati(pozvaniId),
            Postojeci = postojeci
        });
        if (greska != null)
        {
            return greska;
        }

        if (postojeci == null)
        {
            _spremanje.Dodaj(new SudionikDogadaja
            {
                DogadajId = dogadajId,
                KorisnikId = pozvaniId,
                Status = StatusSudionika.Pozvan
            });
        }
        else
        {
            postojeci.Status = StatusSudionika.Pozvan;
        }

        await _spremanje.Spremi();
        return null;
    }

    public async Task<string?> Ukloni(int dogadajId, int organizatorId, int sudionikId)
    {
        var dogadaj = await _dogadaji.Dohvati(dogadajId);
        var zabrana = Zabrana(dogadaj, organizatorId) ?? ZabranaUpravljanja(dogadaj!);
        if (zabrana != null)
        {
            return zabrana;
        }

        var zapis = await _sudionici.Dohvati(dogadajId, sudionikId);
        if (zapis == null || zapis.Status is StatusSudionika.Uklonjen or StatusSudionika.Blokiran)
        {
            return "Igrač nije na popisu ovog događaja.";
        }

        var bioPrijavljen = zapis.Status == StatusSudionika.Prijavljen;
        if (bioPrijavljen)
        {
            zapis.Status = StatusSudionika.Uklonjen;
        }
        else
        {
            _spremanje.Obrisi(zapis);
        }

        await _spremanje.Spremi();
        if (bioPrijavljen)
        {
            await _mjesta.OslobodiMjesto(dogadajId);
        }

        return null;
    }

    public async Task<string?> Blokiraj(int dogadajId, int organizatorId, int korisnikId)
    {
        var dogadaj = await _dogadaji.Dohvati(dogadajId);
        var zabrana = Zabrana(dogadaj, organizatorId) ?? ZabranaUpravljanja(dogadaj!);
        if (zabrana != null)
        {
            return zabrana;
        }

        if (korisnikId == organizatorId)
        {
            return "Ne možeš blokirati samog sebe.";
        }

        if (await _korisnici.Dohvati(korisnikId) == null)
        {
            return "Igrač nije pronađen.";
        }

        var zapis = await _sudionici.Dohvati(dogadajId, korisnikId);
        if (zapis?.Status == StatusSudionika.Blokiran)
        {
            return "Taj igrač već je blokiran na ovom događaju.";
        }

        var bioPrijavljen = zapis?.Status == StatusSudionika.Prijavljen;
        if (zapis == null)
        {
            _spremanje.Dodaj(new SudionikDogadaja
            {
                DogadajId = dogadajId,
                KorisnikId = korisnikId,
                Status = StatusSudionika.Blokiran
            });
        }
        else
        {
            zapis.Status = StatusSudionika.Blokiran;
        }

        await _spremanje.Spremi();
        if (bioPrijavljen)
        {
            await _mjesta.OslobodiMjesto(dogadajId);
        }

        return null;
    }

    public async Task<string?> Odblokiraj(int dogadajId, int organizatorId, int korisnikId)
    {
        var dogadaj = await _dogadaji.Dohvati(dogadajId);
        var zabrana = Zabrana(dogadaj, organizatorId) ?? ZabranaUpravljanja(dogadaj!);
        if (zabrana != null)
        {
            return zabrana;
        }

        var zapis = await _sudionici.Dohvati(dogadajId, korisnikId);
        if (zapis?.Status != StatusSudionika.Blokiran)
        {
            return "Taj igrač nije blokiran na ovom događaju.";
        }

        _spremanje.Obrisi(zapis);
        await _spremanje.Spremi();
        return null;
    }

    public async Task<RezultatOdgovora> Odgovori(int dogadajId, int korisnikId, bool prihvati, IReadOnlyCollection<int> prijave)
    {
        var rezultat = new RezultatOdgovora { Prijave = prijave.ToList() };
        var zapis = await _sudionici.Dohvati(dogadajId, korisnikId);
        var dogadaj = await _dogadaji.Dohvati(dogadajId);
        if (zapis == null || zapis.Status != StatusSudionika.Pozvan || dogadaj == null)
        {
            rezultat.Greska = "Pozivnica nije pronađena ili je već odgovorena.";
            return rezultat;
        }

        if (!prihvati)
        {
            _spremanje.Obrisi(zapis);
            await _spremanje.Spremi();
            return rezultat;
        }

        var prijavaZatvorena = PravilaStatusa.Za(dogadaj.Status).ProvjeriPrijavu();
        if (prijavaZatvorena != null)
        {
            rezultat.Greska = prijavaZatvorena;
            return rezultat;
        }

        if (!await _mjesta.ZauzmiMjesto(dogadajId))
        {
            rezultat.Greska = SinkronizacijaPrijava.Popunjen;
            return rezultat;
        }

        zapis.Status = StatusSudionika.Prijavljen;
        await _spremanje.Spremi();

        if (!rezultat.Prijave.Contains(dogadajId))
        {
            rezultat.Prijave.Add(dogadajId);
        }

        return rezultat;
    }

    private static string? Zabrana(Dogadaj? dogadaj, int organizatorId)
    {
        if (dogadaj == null)
        {
            return NemaDogadaja;
        }

        return dogadaj.OrganizatorId == organizatorId ? null : SamoOrganizator;
    }

    private static string? ZabranaUpravljanja(Dogadaj dogadaj)
    {
        return PravilaStatusa.Za(dogadaj.Status).ProvjeriUpravljanjeSudionicima();
    }
}
