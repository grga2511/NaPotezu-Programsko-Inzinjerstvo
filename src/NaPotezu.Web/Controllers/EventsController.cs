using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Controllers;

[Authorize]
public class EventsController : Controller
{
    private readonly NaPotezuDbContext _db;

    public EventsController(NaPotezuDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var dogadaji = await _db.Dogadaji
            .Include(d => d.Organizator)
            .OrderBy(d => d.Termin)
            .ToListAsync();

        var prijave = DohvatiPrijave();
        var korisnikId = TrenutniKorisnikId();

        return View(dogadaji.Select(d => Prikaz(d, prijave, korisnikId)).ToList());
    }

    public async Task<IActionResult> Details(int id)
    {
        var dogadaj = await _db.Dogadaji
            .Include(d => d.Organizator)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (dogadaj == null)
        {
            return NotFound();
        }

        return View(Prikaz(dogadaj, DohvatiPrijave(), TrenutniKorisnikId()));
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new DogadajFormModel
        {
            Termin = DateTime.Today.AddDays(7).AddHours(18)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DogadajFormModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var dogadaj = new Dogadaj
        {
            Naziv = model.Naziv.Trim(),
            Igra = model.Igra.Trim(),
            Lokacija = model.Lokacija.Trim(),
            Termin = model.Termin!.Value,
            Opis = (model.Opis ?? "").Trim(),
            MaxIgraca = model.MaxIgraca!.Value,
            BrojIgraca = 1,
            OrganizatorId = TrenutniKorisnikId()
        };

        _db.Dogadaji.Add(dogadaj);
        await _db.SaveChangesAsync();

        TempData["Poruka"] = "Događaj je stvoren.";
        return RedirectToAction("Details", new { id = dogadaj.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var dogadaj = await _db.Dogadaji.FindAsync(id);
        if (dogadaj == null)
        {
            return NotFound();
        }

        if (dogadaj.OrganizatorId != TrenutniKorisnikId())
        {
            TempData["Poruka"] = "Samo organizator može uređivati ovaj događaj.";
            return RedirectToAction("Details", new { id });
        }

        return View(new DogadajUredivanjeModel
        {
            Id = dogadaj.Id,
            Naziv = dogadaj.Naziv,
            Igra = dogadaj.Igra,
            BrojIgraca = dogadaj.BrojIgraca,
            Lokacija = dogadaj.Lokacija,
            Termin = dogadaj.Termin,
            Opis = dogadaj.Opis,
            MaxIgraca = dogadaj.MaxIgraca
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(DogadajUredivanjeModel model)
    {
        var dogadaj = await _db.Dogadaji.FindAsync(model.Id);
        if (dogadaj == null)
        {
            return NotFound();
        }

        if (dogadaj.OrganizatorId != TrenutniKorisnikId())
        {
            TempData["Poruka"] = "Samo organizator može uređivati ovaj događaj.";
            return RedirectToAction("Details", new { id = model.Id });
        }

        if (model.MaxIgraca.HasValue && model.MaxIgraca.Value < dogadaj.BrojIgraca)
        {
            ModelState.AddModelError(
                nameof(model.MaxIgraca),
                $"Na događaj je već prijavljeno {dogadaj.BrojIgraca} igrača, pa najveći broj ne može biti manji od toga.");
        }

        if (!ModelState.IsValid)
        {
            model.Naziv = dogadaj.Naziv;
            model.Igra = dogadaj.Igra;
            model.BrojIgraca = dogadaj.BrojIgraca;
            return View(model);
        }

        dogadaj.Lokacija = model.Lokacija.Trim();
        dogadaj.Termin = model.Termin!.Value;
        dogadaj.Opis = (model.Opis ?? "").Trim();
        dogadaj.MaxIgraca = model.MaxIgraca!.Value;

        await _db.SaveChangesAsync();

        TempData["Poruka"] = "Promjene su spremljene.";
        return RedirectToAction("Details", new { id = dogadaj.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Join(int id)
    {
        var dogadaj = await _db.Dogadaji.FindAsync(id);
        if (dogadaj == null)
        {
            return NotFound();
        }

        var prijave = DohvatiPrijave();
        if (prijave.Contains(id))
        {
            TempData["Poruka"] = "Već si prijavljen na ovaj događaj.";
        }
        else if (dogadaj.BrojIgraca >= dogadaj.MaxIgraca)
        {
            TempData["Poruka"] = "Događaj je popunjen.";
        }
        else
        {
            prijave.Add(id);
            SpremiPrijave(prijave);
            TempData["Poruka"] = "Uspješno si se prijavio na događaj.";
        }

        return RedirectToAction("Details", new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Leave(int id)
    {
        if (!await _db.Dogadaji.AnyAsync(d => d.Id == id))
        {
            return NotFound();
        }

        var prijave = DohvatiPrijave();
        if (prijave.Remove(id))
        {
            SpremiPrijave(prijave);
            TempData["Poruka"] = "Odjavio si se s događaja.";
        }
        else
        {
            TempData["Poruka"] = "Nisi prijavljen na ovaj događaj.";
        }

        return RedirectToAction("Details", new { id });
    }

    private EventModel Prikaz(Dogadaj dogadaj, List<int> prijave, int korisnikId)
    {
        var jeOrganizator = dogadaj.OrganizatorId == korisnikId;
        var uSesiji = prijave.Contains(dogadaj.Id);

        return new EventModel
        {
            Id = dogadaj.Id,
            Naziv = dogadaj.Naziv,
            Igra = dogadaj.Igra,
            Lokacija = dogadaj.Lokacija,
            Termin = dogadaj.Termin,
            Opis = dogadaj.Opis,
            BrojIgraca = (!jeOrganizator && uSesiji) ? dogadaj.BrojIgraca + 1 : dogadaj.BrojIgraca,
            MaxIgraca = dogadaj.MaxIgraca,
            Prijavljen = jeOrganizator || uSesiji,
            Organizator = dogadaj.Organizator?.Ime ?? "",
            JeOrganizator = jeOrganizator
        };
    }

    private int TrenutniKorisnikId()
    {
        return int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
    }

    private List<int> DohvatiPrijave()
    {
        var podaci = HttpContext.Session.GetString("Prijave");
        if (podaci == null)
        {
            return new List<int>();
        }

        return JsonSerializer.Deserialize<List<int>>(podaci) ?? new List<int>();
    }

    private void SpremiPrijave(List<int> prijave)
    {
        HttpContext.Session.SetString("Prijave", JsonSerializer.Serialize(prijave));
    }
}
