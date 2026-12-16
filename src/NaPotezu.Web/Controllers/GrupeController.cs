using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.Grupe;

namespace NaPotezu.Web.Controllers;

[Authorize]
public class GrupeController : Controller
{
    private readonly NaPotezuDbContext _db;
    private readonly GrupaFacade _grupe;
    private int MojId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public GrupeController(NaPotezuDbContext db, GrupaFacade grupe)
    {
        _db = db;
        _grupe = grupe;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        return View(new GrupePregledModel
        {
            Grupe = await _db.Grupe.AsNoTracking().Where(g => _db.ClanoviGrupa
                .Any(c => c.GrupaId == g.Id && c.KorisnikId == MojId)).OrderBy(g => g.Naziv).ToListAsync(),
            Pozivnice = await _db.Pozivnice.AsNoTracking().Include(p => p.Grupa)
                .Where(p => p.KorisnikId == MojId && p.Status == StatusPozivnice.NaCekanju).ToListAsync()
        });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        if (!await _grupe.JeClan(id, MojId)) return Forbid();
        var grupa = await _db.Grupe.AsNoTracking().FirstOrDefaultAsync(g => g.Id == id);
        if (grupa == null) return NotFound();
        bool admin = await _grupe.JeAdministrator(id, MojId);
        return View(new GrupaDetaljiModel
        {
            Grupa = grupa, JeAdministrator = admin,
            Clanovi = await _db.ClanoviGrupa.Include(c => c.Korisnik).Where(c => c.GrupaId == id).ToListAsync(),
            Pozivnice = admin ? await _db.Pozivnice.Include(p => p.Korisnik).Where(p => p.GrupaId == id
                && p.Status == StatusPozivnice.NaCekanju).ToListAsync() : new List<Pozivnica>()
        });
    }

    [HttpGet]
    public IActionResult Create() => View(new GrupaFormModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GrupaFormModel model)
    {
        if (!ModelState.IsValid) return View(model);
        int id = await _grupe.Stvori(model, MojId);
        return RedirectToAction("Details", new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        if (!await _grupe.JeAdministrator(id, MojId)) return Forbid();
        var grupa = await _db.Grupe.FindAsync(id);
        return View(new GrupaFormModel { Naziv = grupa!.Naziv, Opis = grupa.Opis });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GrupaFormModel model)
    {
        if (!await _grupe.JeAdministrator(id, MojId)) return Forbid();
        if (!ModelState.IsValid) return View(model);
        TempData["Poruka"] = await _grupe.Uredi(id, model, MojId) ?? "Podaci grupe su spremljeni.";
        return RedirectToAction("Details", new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Pozovi(PozivanjeModel model)
    {
        if (!await _grupe.JeAdministrator(model.GrupaId, MojId)) return Forbid();
        if (!ModelState.IsValid)
        {
            TempData["Poruka"] = "Upiši ispravnu e-mail adresu.";
        }
        else
        {
            string? greska = await _grupe.Pozovi(model, MojId);
            TempData["Poruka"] = greska ?? "Pozivnica je poslana u aplikaciji.";
        }
        return RedirectToAction("Details", new { id = model.GrupaId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Odgovori(int id, bool prihvati)
    {
        TempData["Poruka"] = await _grupe.Odgovori(id, MojId, prihvati)
            ?? (prihvati ? "Pridružio si se grupi." : "Pozivnica je odbijena.");
        return RedirectToAction("Index");
    }
}
