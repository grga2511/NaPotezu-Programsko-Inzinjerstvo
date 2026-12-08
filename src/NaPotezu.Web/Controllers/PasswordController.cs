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
public class PasswordController : Controller
{
    private readonly PromjenaLozinkeService _lozinke;

    public PasswordController(PromjenaLozinkeService lozinke)
    {
        _lozinke = lozinke;
    }

    [HttpGet]
    public IActionResult Change()
    {
        return View(new PromjenaLozinkeModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Change(PromjenaLozinkeModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        int id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        string? greska = await _lozinke.Promijeni(id, model.TrenutnaLozinka, model.NovaLozinka);
        if (greska != null)
        {
            ModelState.AddModelError("", greska);
            return View(model);
        }

        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Promijenjena");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Promijenjena()
    {
        return View();
    }
}
