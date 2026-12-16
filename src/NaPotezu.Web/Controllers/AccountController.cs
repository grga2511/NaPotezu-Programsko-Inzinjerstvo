using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Controllers;

public class AccountController : Controller
{
    private readonly NaPotezuDbContext _db;

    public AccountController(NaPotezuDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Events");
        }

        return View(new LoginModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        // Zamijenjen test sustav sa podatcima iz baze
        var email = model.Email.Trim().ToLowerInvariant();

        var korisnik = await _db.Korisnici.FirstOrDefaultAsync(
            k => k.Email.Trim().ToLower() == email
                 && k.Lozinka == model.Password);

        if (korisnik == null || korisnik.Blokiran)
        {
            ModelState.AddModelError("", "Podaci nisu ispravni.");
            return View(model);
        }

        await PrijaviKorisnika(korisnik);
        return VratiNaStranicu(model.ReturnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Demo(string? returnUrl)
    {
        // Demo prijava nikada ne smije otvoriti račun administratora ili moderatora.
        var korisnik = await _db.Korisnici.FirstOrDefaultAsync(k =>
            k.Email == "demo@napotezu.hr" && k.Uloga == Uloge.Korisnik && !k.Blokiran);
        if (korisnik == null)
        {
            ModelState.AddModelError("", "Nema dostupnih računa za demo prijavu.");
            return View("Login", new LoginModel { ReturnUrl = returnUrl });
        }
        await PrijaviKorisnika(korisnik);
        return VratiNaStranicu(returnUrl);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    private async Task PrijaviKorisnika(Korisnik korisnik)
    {
        // Kolačić omogućuje da prijava ostane aktivna pri otvaranju druge stranice.
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, korisnik.Id.ToString()),
            new Claim(ClaimTypes.Name, korisnik.Ime),
            new Claim(ClaimTypes.Role, korisnik.Uloga)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
    }

    private IActionResult VratiNaStranicu(string? returnUrl)
    {
        // Povratak dopuštamo samo na stranice naše aplikacije.
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "Events");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }
}
