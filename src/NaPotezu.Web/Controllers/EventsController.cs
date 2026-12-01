using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Controllers;

[Authorize]
public class EventsController : Controller
{
    public IActionResult Index()
    {
        return View(DohvatiDogadaje());
    }

    public IActionResult Details(int id)
    {
        var dogadaj = DohvatiDogadaje().Find(d => d.Id == id);
        if (dogadaj == null)
        {
            return NotFound();
        }

        return View(dogadaj);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Join(int id)
    {
        var dogadaj = DohvatiDogadaje().Find(d => d.Id == id);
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
    public IActionResult Leave(int id)
    {
        if (!DohvatiDogadaje().Any(d => d.Id == id))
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

    private List<EventModel> DohvatiDogadaje()
    {
        // Ogledni događaji. Kasnije ih možemo dohvaćati iz baze.
        var dogadaji = new List<EventModel>
        {
            new EventModel
            {
                Id = 1, Naziv = "Večer Catana", Igra = "Catan",
                Lokacija = "Igraonica 1", Termin = "Četvrtak, 18:00",
                Opis = "Opuštena partija Catana. Dobrodošli su i početnici.",
                BrojIgraca = 3, MaxIgraca = 4
            },
            new EventModel
            {
                Id = 2, Naziv = "Prijateljski šah", Igra = "Šah",
                Lokacija = "Igraonica 2", Termin = "Petak, 17:00",
                Opis = "Prijateljske partije šaha za sve razine iskustva.",
                BrojIgraca = 6, MaxIgraca = 8
            },
            new EventModel
            {
                Id = 3, Naziv = "Uno druženje", Igra = "Uno",
                Lokacija = "Igraonica 1", Termin = "Subota, 19:00",
                Opis = "Druženje uz Uno. Ovaj ogledni događaj već je popunjen.",
                BrojIgraca = 4, MaxIgraca = 4
            }
        };

        var prijave = DohvatiPrijave();
        foreach (var dogadaj in dogadaji)
        {
            dogadaj.Prijavljen = prijave.Contains(dogadaj.Id);
            if (dogadaj.Prijavljen)
            {
                dogadaj.BrojIgraca++;
            }
        }

        return dogadaji;
    }
}
