using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaPotezu.Web.Services;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Controllers;

[Authorize]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
// S: kontroler prima HTTP zahtjev i vraća odgovor, dok poslovna pravila izvršava servis.
public class ProfileController : Controller
{
    private readonly ProfilService _profil;

    public ProfileController(ProfilService profil)
    {
        _profil = profil;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        int id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        ProfilModel? model = await _profil.Dohvati(id);
        if (model == null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfilModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // ID dolazi iz prijave. Korisnik obrascem ne bira čiji profil mijenja.
        int id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        string? greska = await _profil.Spremi(id, model);
        if (greska != null)
        {
            ModelState.AddModelError("", greska);
            return View(model);
        }

        TempData["PorukaProfila"] = "Profil je uspješno spremljen.";
        return RedirectToAction("Index");
    }
}
