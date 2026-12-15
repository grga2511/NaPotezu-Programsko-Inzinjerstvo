using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services;

namespace NaPotezu.Web.Controllers;

[Authorize]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
// S: kontroler prima HTTP zahtjev i vraća odgovor, dok filtriranje izvršava servis.
public class EventFilterController : Controller
{
    // Isti europski oblik datuma koji aplikacija već koristi za prikaz događaja (dd.MM.yyyy.).
    private static readonly string[] OblikDatuma =
        { "dd.MM.yyyy", "d.M.yyyy", "dd.M.yyyy", "d.MM.yyyy" };

    private readonly FiltriranjeDogadajaService _filtriranje;

    // D: kontroler ovisi o servisu, a ne o bazi ni o pojedinim filtrima.
    public EventFilterController(FiltriranjeDogadajaService filtriranje)
    {
        _filtriranje = filtriranje;
    }

    // Filtriranje ništa ne mijenja, pa koristimo GET. Kriteriji ostaju u adresi stranice.
    [HttpGet]
    public async Task<IActionResult> Index(string? lokacija, string? igra, string? od, string? @do)
    {
        FiltarDogadajaModel model = new FiltarDogadajaModel();
        model.Lokacija = lokacija;
        model.Igra = igra;
        model.Od = od;
        model.Do = @do;
        model.Ogranicenje = FiltriranjeDogadajaService.NajviseRezultata;

        // Datum stiže kao tekst u europskom obliku, pa ga prvo pokušavamo pretvoriti.
        // Pogrešan oblik prijavljujemo prije nego dotaknemo servis i bazu.
        if (!Parsiraj(od, out DateTime? odDatum))
        {
            ModelState.AddModelError("", "Datum 'od' nije u ispravnom obliku. Upiši ga kao dd.mm.gggg.");
        }
        if (!Parsiraj(@do, out DateTime? doDatum))
        {
            ModelState.AddModelError("", "Datum 'do' nije u ispravnom obliku. Upiši ga kao dd.mm.gggg.");
        }
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        KriterijFiltra kriterij = FiltriranjeDogadajaService.Ocisti(lokacija, igra, odDatum, doDatum);
        RezultatFiltriranja rezultat = await _filtriranje.Filtriraj(kriterij);

        if (rezultat.Greska != null)
        {
            ModelState.AddModelError("", rezultat.Greska);
            return View(model);
        }

        model.BrojKriterija = rezultat.BrojKriterija;
        model.Rezultati = rezultat.Dogadaji;
        return View(model);
    }

    // Prazan unos je ispravan i znači da taj kriterij nije zadan.
    private static bool Parsiraj(string? tekst, out DateTime? rezultat)
    {
        rezultat = null;
        if (string.IsNullOrWhiteSpace(tekst))
        {
            return true;
        }

        // Krajnja točka prati hrvatski zapis datuma (npr. 25.12.2026.), ali nije obavezna.
        string ocisceno = tekst.Trim().TrimEnd('.');
        bool uspjeh = DateTime.TryParseExact(
            ocisceno, OblikDatuma, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime datum);

        if (uspjeh)
        {
            rezultat = datum;
        }
        return uspjeh;
    }
}
