using NaPotezu.Web.Data;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public class SinkronizacijaPrijava : ISinkronizacijaPrijava
{
    public const string Uklonjen = "Organizator te uklonio s ovog događaja.";
    public const string Popunjen = "Događaj je popunjen.";
    public const string Blokiran = "Organizator ti je zabranio sudjelovanje na ovom događaju.";

    private readonly ICitanjeSudionika _sudionici;
    private readonly ISpremanjeSudionika _spremanje;
    private readonly ICitanjeDogadaja _dogadaji;
    private readonly ISpremanjeDogadaja _mjesta;

    public SinkronizacijaPrijava(
        ICitanjeSudionika sudionici,
        ISpremanjeSudionika spremanje,
        ICitanjeDogadaja dogadaji,
        ISpremanjeDogadaja mjesta)
    {
        _sudionici = sudionici;
        _spremanje = spremanje;
        _dogadaji = dogadaji;
        _mjesta = mjesta;
    }

    public static string Oznaka(int korisnikId, IEnumerable<int> prijave)
    {
        return korisnikId + ":" + string.Join(",", prijave.Distinct().OrderBy(id => id));
    }

    public static bool ProcitajOznaku(string? oznakaSesije, int korisnikId, out HashSet<int> zadnjeUskladene)
    {
        zadnjeUskladene = new HashSet<int>();
        if (oznakaSesije == null)
        {
            return true;
        }

        var dijelovi = oznakaSesije.Split(':');
        if (dijelovi.Length != 2 || dijelovi[0] != korisnikId.ToString())
        {
            return false;
        }

        foreach (var dio in dijelovi[1].Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            if (int.TryParse(dio, out var id))
            {
                zadnjeUskladene.Add(id);
            }
        }

        return true;
    }

    public async Task<RezultatUskladivanja> Uskladi(int korisnikId, IReadOnlyCollection<int> sesija, string? oznakaSesije)
    {
        var rezultat = new RezultatUskladivanja();
        var vlastitaSesija = ProcitajOznaku(oznakaSesije, korisnikId, out var zadnjeUskladene);
        var uSesiji = vlastitaSesija ? sesija.Distinct().ToList() : new List<int>();
        var zapisi = await _sudionici.ZaKorisnika(korisnikId);
        var prijavljeni = zapisi
            .Where(z => z.Status == StatusSudionika.Prijavljen)
            .Select(z => z.DogadajId)
            .ToHashSet();

        foreach (var dogadajId in uSesiji)
        {
            if (prijavljeni.Contains(dogadajId))
            {
                rezultat.Prijave.Add(dogadajId);
                continue;
            }

            var zapis = zapisi.FirstOrDefault(z => z.DogadajId == dogadajId);
            if (zapis?.Status == StatusSudionika.Uklonjen)
            {
                rezultat.Odbijeni[dogadajId] = Uklonjen;
                continue;
            }

            if (zapis?.Status == StatusSudionika.Blokiran)
            {
                rezultat.Odbijeni[dogadajId] = Blokiran;
                continue;
            }

            var dogadaj = zapis?.Dogadaj ?? await _dogadaji.Dohvati(dogadajId);
            if (dogadaj == null)
            {
                continue;
            }

            if (dogadaj.OrganizatorId == korisnikId)
            {
                rezultat.Prijave.Add(dogadajId);
                continue;
            }

            if (zadnjeUskladene.Contains(dogadajId))
            {
                continue;
            }

            var prijavaZatvorena = PravilaStatusa.Za(dogadaj.Status).ProvjeriPrijavu();
            if (prijavaZatvorena != null)
            {
                rezultat.Odbijeni[dogadajId] = prijavaZatvorena;
                continue;
            }

            if (!await _mjesta.ZauzmiMjesto(dogadajId))
            {
                rezultat.Odbijeni[dogadajId] = Popunjen;
                continue;
            }

            if (zapis == null)
            {
                _spremanje.Dodaj(new SudionikDogadaja
                {
                    DogadajId = dogadajId,
                    KorisnikId = korisnikId,
                    Status = StatusSudionika.Prijavljen
                });
            }
            else
            {
                zapis.Status = StatusSudionika.Prijavljen;
            }

            await _spremanje.Spremi();
            rezultat.Prijave.Add(dogadajId);
        }

        foreach (var zapis in zapisi.Where(z => z.Status == StatusSudionika.Prijavljen && !uSesiji.Contains(z.DogadajId)))
        {
            var odjavaZatvorena = PravilaStatusa.Za(zapis.Dogadaj!.Status).ProvjeriOdjavu();
            if (zadnjeUskladene.Contains(zapis.DogadajId) && odjavaZatvorena != null)
            {
                rezultat.Odbijeni[zapis.DogadajId] = odjavaZatvorena;
                rezultat.Prijave.Add(zapis.DogadajId);
            }
            else if (zadnjeUskladene.Contains(zapis.DogadajId))
            {
                _spremanje.Obrisi(zapis);
                await _spremanje.Spremi();
                await _mjesta.OslobodiMjesto(zapis.DogadajId);
            }
            else
            {
                rezultat.Prijave.Add(zapis.DogadajId);
            }
        }

        rezultat.OznakaSesije = Oznaka(korisnikId, rezultat.Prijave);
        return rezultat;
    }
}
