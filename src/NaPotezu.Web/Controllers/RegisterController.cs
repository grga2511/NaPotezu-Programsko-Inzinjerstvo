using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services;

namespace NaPotezu.Web.Controllers;

[AllowAnonymous]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public class RegisterController : Controller
{
    private readonly RegistracijaService _registracija;

    public RegisterController(RegistracijaService registracija)
    {
        _registracija = registracija;
    }

    [HttpGet]
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Profile");
        }

        return View(new RegistracijaModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(RegistracijaModel model)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Profile");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string? greska = await _registracija.Registriraj(model);

        if (greska != null)
        {
            ModelState.AddModelError("", greska);
            return View(model);
        }

        TempData["PorukaPrijave"] =
            "Račun je napravljen. Sada se možeš prijaviti.";

        return RedirectToAction("Login", "Account");
    }
}
