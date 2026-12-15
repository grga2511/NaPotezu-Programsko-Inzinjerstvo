using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Controllers;

[Authorize]
public class UlogeController : Controller
{
    private readonly NaPotezuDbContext _db;

    public UlogeController(NaPotezuDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Promijeni(string uloga)
    {
        if (uloga != Uloge.Korisnik && uloga != Uloge.Moderator && uloga != Uloge.Administrator)
        {
            return BadRequest();
        }

        // Obrazac može mijenjati samo ulogu korisnika koji je trenutno prijavljen.
        int id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var korisnik = await _db.Korisnici.FindAsync(id);
        if (korisnik == null) return NotFound();

        korisnik.Uloga = uloga;
        await _db.SaveChangesAsync();
        TempData["PorukaProfila"] = "Tvoja uloga sada je: " + uloga;
        // ProvjeraPrijave na sljedećem zahtjevu osvježava ulogu u prijavi.
        return RedirectToAction("Index", "Profile");
    }
}
