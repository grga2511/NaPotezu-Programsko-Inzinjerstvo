using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaPotezu.Web.Services;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Controllers;

[Authorize]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
// S: kontroler prima HTTP zahtjev i vraća odgovor, dok poslovna pravila izvršava servis.
public class AccountDeletionController : Controller
{
    private readonly BrisanjeRacunaService _brisanje;

    public AccountDeletionController(BrisanjeRacunaService brisanje)
    {
        _brisanje = brisanje;
    }

    [HttpGet]
    public IActionResult Delete()
    {
        return View(new BrisanjeRacunaModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(BrisanjeRacunaModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        int id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        string? greska = await _brisanje.Obrisi(id, model.Lozinka, model.PotvrdaBrisanja);
        if (greska != null)
        {
            ModelState.AddModelError("", greska);
            return View(model);
        }

        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Obrisan");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Obrisan()
    {
        return View();
    }
}
