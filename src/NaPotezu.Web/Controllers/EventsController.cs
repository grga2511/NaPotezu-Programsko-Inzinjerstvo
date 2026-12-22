using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.UpravljanjeDogadajima;

namespace NaPotezu.Web.Controllers;

[Authorize]
public class EventsController : Controller
{
    private const string OznakaPrijava = "PrijaveKorisnika";

    private readonly IUpravljanjeDogadajima _dogadaji;
    private readonly IUpravljanjeSudionicima _sudionici;
    private readonly ISinkronizacijaPrijava _sinkronizacija;

    public EventsController(
        IUpravljanjeDogadajima dogadaji,
        IUpravljanjeSudionicima sudionici,
        ISinkronizacijaPrijava sinkronizacija)
    {
        _dogadaji = dogadaji;
        _sudionici = sudionici;
        _sinkronizacija = sinkronizacija;
    }

    public async Task<IActionResult> Index()
    {
        var prijave = await UskladiPrijave();
        var popis = await _dogadaji.Popis(prijave.Prijave, TrenutniKorisnikId());
        ViewData["Pozivnice"] = await _sudionici.MojePozivnice(TrenutniKorisnikId());
        ViewData["Statusi"] = popis.Statusi;
        return View(popis.Dogadaji);
    }

    public async Task<IActionResult> Details(int id, string? pretraga)
    {
        var prijave = await UskladiPrijave();
        var dogadaj = await _dogadaji.Detalji(id, prijave.Prijave, TrenutniKorisnikId());

        if (dogadaj == null)
        {
            return NotFound();
        }

        if (prijave.Odbijeni.TryGetValue(id, out var razlog))
        {
            TempData["Poruka"] = razlog;
        }

        ViewData["Sudionici"] = await _sudionici.Pregled(id, TrenutniKorisnikId(), pretraga);
        return View(dogadaj);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pokreni(int id)
    {
        TempData["Poruka"] = await _dogadaji.Pokreni(id, TrenutniKorisnikId())
            ?? "Događaj je pokrenut. Prijave i pozivnice su zatvorene.";
        return RedirectToAction("Details", new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Zatvori(int id)
    {
        TempData["Poruka"] = await _dogadaji.Zatvori(id, TrenutniKorisnikId())
            ?? "Događaj je zatvoren.";
        return RedirectToAction("Details", new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Blokiraj(int id, int korisnikId)
    {
        TempData["Poruka"] = await _sudionici.Blokiraj(id, TrenutniKorisnikId(), korisnikId)
            ?? "Igraču je zabranjeno sudjelovanje na ovom događaju.";
        return RedirectToAction("Details", new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Odblokiraj(int id, int korisnikId)
    {
        TempData["Poruka"] = await _sudionici.Odblokiraj(id, TrenutniKorisnikId(), korisnikId)
            ?? "Igrač je odblokiran.";
        return RedirectToAction("Details", new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pozovi(int id, int korisnikId)
    {
        TempData["Poruka"] = await _sudionici.Pozovi(id, TrenutniKorisnikId(), korisnikId)
            ?? "Pozivnica je poslana.";
        return RedirectToAction("Details", new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ukloni(int id, int korisnikId)
    {
        TempData["Poruka"] = await _sudionici.Ukloni(id, TrenutniKorisnikId(), korisnikId)
            ?? "Igrač je uklonjen s događaja.";
        return RedirectToAction("Details", new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> OdgovoriNaPozivnicu(int id, bool prihvati)
    {
        var prijave = await UskladiPrijave();
        var rezultat = await _sudionici.Odgovori(id, TrenutniKorisnikId(), prihvati, prijave.Prijave);
        SpremiPrijave(rezultat.Prijave);
        TempData["Poruka"] = rezultat.Greska
            ?? (prihvati ? "Prihvatio si pozivnicu i prijavljen si na događaj." : "Pozivnica je odbijena.");
        return RedirectToAction("Details", new { id });
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(_dogadaji.NoviObrazac());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DogadajFormModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var id = await _dogadaji.Stvori(model, TrenutniKorisnikId());

        TempData["Poruka"] = "Događaj je stvoren.";
        return RedirectToAction("Details", new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var rezultat = await _dogadaji.ObrazacZaUredivanje(id, TrenutniKorisnikId());
        if (rezultat.Stanje == StanjeUredivanja.NijePronaden)
        {
            return NotFound();
        }

        if (rezultat.Stanje is StanjeUredivanja.NijeOrganizator or StanjeUredivanja.Zakljucano)
        {
            TempData["Poruka"] = rezultat.Poruka;
            return RedirectToAction("Details", new { id });
        }

        return View(rezultat.Model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(DogadajUredivanjeModel model)
    {
        var rezultat = await _dogadaji.Uredi(model, TrenutniKorisnikId(), ModelState.IsValid);
        if (rezultat.Stanje == StanjeUredivanja.NijePronaden)
        {
            return NotFound();
        }

        if (rezultat.Stanje is StanjeUredivanja.NijeOrganizator or StanjeUredivanja.Zakljucano)
        {
            TempData["Poruka"] = rezultat.Poruka;
            return RedirectToAction("Details", new { id = model.Id });
        }

        if (rezultat.Stanje == StanjeUredivanja.NeispravanUnos)
        {
            if (rezultat.Greska != null)
            {
                ModelState.AddModelError(rezultat.Greska.Polje, rezultat.Greska.Poruka);
            }

            return View(rezultat.Model);
        }

        TempData["Poruka"] = "Promjene su spremljene.";
        return RedirectToAction("Details", new { id = model.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Join(int id)
    {
        var dogadaj = await _dogadaji.Pronadi(id);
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
        if (!await _dogadaji.Postoji(id))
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

    private async Task<RezultatUskladivanja> UskladiPrijave()
    {
        var rezultat = await _sinkronizacija.Uskladi(
            TrenutniKorisnikId(),
            DohvatiPrijave(),
            HttpContext.Session.GetString(OznakaPrijava));

        SpremiPrijave(rezultat.Prijave);
        HttpContext.Session.SetString(OznakaPrijava, rezultat.OznakaSesije);
        return rezultat;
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
