using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services;

namespace NaPotezu.Web.Controllers;

[Authorize(Roles = Uloge.Administrator)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public class AdministracijaController : Controller
{
    private readonly NaPotezuDbContext _db;
    private readonly AdministratorskoBrisanjeService _brisanje;
    public AdministracijaController(NaPotezuDbContext db, AdministratorskoBrisanjeService brisanje)
    { _db = db; _brisanje = brisanje; }

    [HttpGet]
    public async Task<IActionResult> Index()
        => View(await _db.Korisnici.AsNoTracking().OrderBy(k => k.Ime).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> Obrisi(int id)
    {
        var model = await _brisanje.Pregled(id);
        if (model == null)
        {
            return NotFound();
        }
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Obrisi(int id, bool potvrda)
    {
        int mojId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var greska = await _brisanje.Obrisi(id, mojId, potvrda);
        if (greska == null)
        {
            TempData["Poruka"] = "Korisnik je trajno obrisan iz baze.";
            return RedirectToAction("Index");
        }
        var model = await _brisanje.Pregled(id);
        if (model == null) return NotFound();
        ModelState.AddModelError("", greska);
        return View(model);
    }
}
