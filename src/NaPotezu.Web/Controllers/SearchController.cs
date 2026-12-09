using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services;

namespace NaPotezu.Web.Controllers;

[Authorize]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
// S: kontroler prima HTTP zahtjev i vraća odgovor, dok pretragu izvršava servis.
public class SearchController : Controller
{
    private readonly PretragaKorisnikaService _pretraga;

    public SearchController(PretragaKorisnikaService pretraga)
    {
        _pretraga = pretraga;
    }

    // Pretraga ništa ne mijenja, pa koristimo GET. Upit ostaje u adresi stranice.
    [HttpGet]
    public async Task<IActionResult> Index(string? upit)
    {
        PretragaKorisnikaModel model = new PretragaKorisnikaModel();

        // Prvi dolazak na stranicu: prikazujemo prazan obrazac, bez poruke o greški.
        if (string.IsNullOrWhiteSpace(upit))
        {
            return View(model);
        }

        // ID dolazi iz prijave, pa korisnik ne može izuzeti tuđi račun iz rezultata.
        int id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        RezultatPretrage rezultat = await _pretraga.Pretrazi(id, upit);

        // Kontroler iz odgovora servisa puni model za prikaz.
        model.Upit = rezultat.Upit;
        model.Ogranicenje = rezultat.Ogranicenje;

        if (rezultat.Greska != null)
        {
            ModelState.AddModelError("", rezultat.Greska);
            return View(model);
        }

        model.Pretrazeno = true;
        model.Rezultati = rezultat.Korisnici;
        return View(model);
    }
}
