using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.Predmeti;

namespace NaPotezu.Web.Controllers;

[Authorize]
public class PredmetiController : Controller
{
    private readonly NaPotezuDbContext _db;
    private readonly ObradaPredmetaService _obrada;
    private int MojId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public PredmetiController(NaPotezuDbContext db, ObradaPredmetaService obrada)
    {
        _db = db;
        _obrada = obrada;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string sortiranje = "prioritet", bool otvoreni = true)
    {
        ViewData["Sortiranje"] = sortiranje;
        ViewData["Otvoreni"] = otvoreni;
        var upit = _db.Predmeti.AsNoTracking().Include(p => p.Autor)
            .Include(p => p.Dodijeljen).AsQueryable();
        if (!User.IsInRole(Uloge.Administrator)) upit = upit.Where(p => p.AutorId == MojId);
        if (otvoreni) upit = upit.Where(p => p.Status != StatusPredmeta.Rijeseno);
        var predmeti = await upit.ToListAsync();

        // Strategy: ovisno o izboru uzimamo drugi objekt za sortiranje.
        IStrategijaSortiranja strategija = new SortiranjePoPrioritetu();
        if (sortiranje == "datum")
        {
            strategija = new SortiranjePoDatumu();
        }
        return View(strategija.Sortiraj(predmeti));
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PripremiKorisnike();
        return View(new NoviPredmetModel { Vrsta = VrstaPredmeta.Podrska });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NoviPredmetModel model)
    {
        if (ModelState.IsValid)
        {
            var greska = await _obrada.Stvori(model, MojId);
            if (greska == null)
            {
                TempData["Poruka"] = "Predmet je poslan administratorima.";
                return RedirectToAction("Index");
            }
            ModelState.AddModelError("", greska);
        }
        await PripremiKorisnike();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var predmet = await _db.Predmeti.AsNoTracking().Include(p => p.Autor)
            .Include(p => p.PrijavljeniKorisnik).Include(p => p.Dodijeljen).FirstOrDefaultAsync(p => p.Id == id);
        if (predmet == null) return NotFound();
        if (!User.IsInRole(Uloge.Administrator) && predmet.AutorId != MojId) return Forbid();
        return View(new PredmetDetaljiModel
        {
            Predmet = predmet,
            Obrada = new ObradaPredmetaModel
            {
                Id = id, Status = predmet.Status, Prioritet = predmet.Prioritet,
                DodijeljenId = predmet.DodijeljenId, Napomena = predmet.Napomena
            },
            Administratori = User.IsInRole(Uloge.Administrator)
                ? await _db.Korisnici.Where(k => k.Uloga == Uloge.Administrator && !k.Blokiran).ToListAsync()
                : new List<Korisnik>()
        });
    }

    [Authorize(Roles = Uloge.Administrator)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Spremi([Bind(Prefix = "Obrada")] ObradaPredmetaModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Poruka"] = "Provjeri status, prioritet i duljinu napomene.";
        }
        else
        {
            string? greska = await _obrada.Spremi(model, MojId);
            TempData["Poruka"] = greska ?? "Predmet je ažuriran.";
        }
        return RedirectToAction("Details", new { id = model.Id });
    }

    private async Task PripremiKorisnike()
    {
        ViewData["Korisnici"] = await _db.Korisnici.AsNoTracking().Where(k => k.Id != MojId)
            .OrderBy(k => k.Ime).Select(k => new OdabirKorisnika { Id = k.Id, Ime = k.Ime }).ToListAsync();
    }
}
