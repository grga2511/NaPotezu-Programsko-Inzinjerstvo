using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.Moderacija;

namespace NaPotezu.Web.Controllers;

[Authorize]
public class ModeracijaController : Controller
{
    private readonly NaPotezuDbContext _db;
    private readonly ModeracijaService _moderacija;
    private int MojId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public ModeracijaController(NaPotezuDbContext db, ModeracijaService moderacija)
    { _db = db; _moderacija = moderacija; }

    [Authorize(Roles = Uloge.Moderacija), HttpGet]
    public async Task<IActionResult> Index()
    {
        return View(await _db.Korisnici.AsNoTracking().Where(k => k.Uloga == Uloge.Korisnik)
            .OrderBy(k => k.Ime).ToListAsync());
    }

    [Authorize(Roles = Uloge.Moderacija), HttpGet]
    public async Task<IActionResult> Mjera(int id)
    {
        var korisnik = await _db.Korisnici.FindAsync(id);
        if (korisnik == null) return NotFound();
        ViewData["Korisnik"] = korisnik.Ime;
        return View(new MjeraModel { KorisnikId = id });
    }

    [Authorize(Roles = Uloge.Moderacija)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Mjera(MjeraModel model)
    {
        if (ModelState.IsValid)
        {
            var greska = await _moderacija.Primijeni(model, MojId);
            if (greska == null)
            {
                TempData["Poruka"] = "Mjera je spremljena u evidenciju.";
                return RedirectToAction("Evidencija");
            }
            ModelState.AddModelError("", greska);
        }
        ViewData["Korisnik"] = (await _db.Korisnici.FindAsync(model.KorisnikId))?.Ime ?? "Obrisan korisnik";
        return View(model);
    }

    [Authorize(Roles = Uloge.Moderacija), HttpGet]
    public async Task<IActionResult> Evidencija()
    {
        return View(await _db.ModeratorskeEvidencije.AsNoTracking().Include(m => m.Moderator)
            .OrderByDescending(m => m.KreiranaUtc).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> MojeMjere()
    {
        return View(await _db.ModeratorskeEvidencije.AsNoTracking().Where(m => m.KorisnikId == MojId)
            .OrderByDescending(m => m.KreiranaUtc).ToListAsync());
    }
}
