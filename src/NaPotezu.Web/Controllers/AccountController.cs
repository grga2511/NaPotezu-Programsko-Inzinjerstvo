using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Controllers;

public class AccountController : Controller
{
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

        // Privremeni podaci za demonstraciju. Kasnije ih zamjenjujemo bazom korisnika.
        if (model.Email.Trim().ToLowerInvariant() != "demo@napotezu.hr" || model.Password != "Igra123!")
        {
            ModelState.AddModelError("", "Podaci nisu ispravni.");
            return View(model);
        }

        await PrijaviDemoKorisnika();
        return VratiNaStranicu(model.ReturnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Demo(string? returnUrl)
    {
        await PrijaviDemoKorisnika();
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

    private async Task PrijaviDemoKorisnika()
    {
        // Kolačić omogućuje da prijava ostane aktivna pri otvaranju druge stranice.
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, "demo-player"),
            new Claim(ClaimTypes.Name, "Igrač")
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var korisnik = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, korisnik);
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
}
