using NaPotezu.Web.Data;
using NaPotezu.Web.Data.Filtri;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.Filtri;
using NaPotezu.Web.Services.Pravila;

namespace NaPotezu.Web.Services;

// S: ovaj servis provodi filtriranje događaja, odvojeno od HTTP-a i od rada SQLite spremišta.
// Provjeru kriterija prepuštamo pravilima, sastavljanje filtra graditelju, a dohvat spremištu.
public class FiltriranjeDogadajaService
{
    // Ograničenje čuva stranicu preglednom i sprječava ispis cijele tablice događaja.
    public const int NajviseRezultata = 50;

    private readonly IFiltriranjeDogadaja _spremiste;
    private readonly IEnumerable<IzvorFiltra> _izvori;
    private readonly ProvjeraFiltra _provjera;

    // D: ovisimo o sučelju i o apstrakcijama izvora i pravila,
    // a ne o DogadajiBaza ili NaPotezuDbContext.
    public FiltriranjeDogadajaService(
        IFiltriranjeDogadaja spremiste,
        IEnumerable<IzvorFiltra> izvori,
        ProvjeraFiltra provjera)
    {
        _spremiste = spremiste;
        _izvori = izvori;
        _provjera = provjera;
    }

    public async Task<RezultatFiltriranja> Filtriraj(KriterijFiltra kriterij)
    {
        RezultatFiltriranja rezultat = new RezultatFiltriranja();
        rezultat.Ogranicenje = NajviseRezultata;

        string? greska = _provjera.Provjeri(kriterij);
        if (greska != null)
        {
            rezultat.Greska = greska;
            return rezultat;
        }

        // Graditelj pita svaki izvor za njegov dio i sastavlja kompozit.
        // Prazni kriteriji daju prazan kompozit, pa korisnik vidi sve događaje.
        GraditeljFiltra graditelj = new GraditeljFiltra().DodajIz(_izvori, kriterij);
        FiltarDogadaja filtar = graditelj.Izgradi();

        rezultat.BrojKriterija = graditelj.Broj;

        List<Dogadaj> dogadaji = await _spremiste.Filtriraj(filtar, NajviseRezultata);

        foreach (Dogadaj dogadaj in dogadaji)
        {
            NadeniDogadaj nadeni = new NadeniDogadaj();
            nadeni.Id = dogadaj.Id;
            nadeni.Naziv = dogadaj.Naziv;
            nadeni.Igra = dogadaj.Igra;
            nadeni.Lokacija = dogadaj.Lokacija;
            nadeni.Termin = dogadaj.Termin;
            nadeni.BrojIgraca = dogadaj.BrojIgraca;
            nadeni.MaxIgraca = dogadaj.MaxIgraca;
            nadeni.Organizator = dogadaj.Organizator?.Ime ?? "";
            rezultat.Dogadaji.Add(nadeni);
        }

        return rezultat;
    }

    // Suvišne razmake mičemo i tekst spuštamo u mala slova prije filtriranja,
    // da " Catan " pronađe isto što i "catan".
    public static KriterijFiltra Ocisti(string? lokacija, string? igra, DateTime? od, DateTime? doDatuma)
    {
        KriterijFiltra kriterij = new KriterijFiltra();
        kriterij.Lokacija = (lokacija ?? "").Trim().ToLowerInvariant();
        kriterij.Igra = (igra ?? "").Trim().ToLowerInvariant();
        kriterij.Od = od;
        kriterij.Do = doDatuma;
        return kriterij;
    }
}
