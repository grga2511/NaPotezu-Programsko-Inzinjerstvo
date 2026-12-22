using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using NaPotezu.DogadajiTestovi.Pomoc;
using NaPotezu.Web.Controllers;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.UpravljanjeDogadajima;

namespace NaPotezu.DogadajiTestovi.Jedinicni;

public class EventsControllerTestovi
{
    private readonly Mock<IUpravljanjeDogadajima> _dogadaji = new();
    private readonly Mock<IUpravljanjeSudionicima> _sudionici = new();
    private readonly Mock<ISinkronizacijaPrijava> _sinkronizacija = new();
    private readonly TestnaSesija _sesija = new();

    private EventsController Kontroler()
    {
        var kontekst = new DefaultHttpContext { Session = _sesija };
        kontekst.User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "1") }, "Test"));
        return new EventsController(_dogadaji.Object, _sudionici.Object, _sinkronizacija.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = kontekst },
            TempData = new TempDataDictionary(kontekst, Mock.Of<ITempDataProvider>())
        };
    }

    private void Uskladeno(List<int> prijave, Dictionary<int, string>? odbijeni = null)
    {
        _sinkronizacija.Setup(s => s.Uskladi(It.IsAny<int>(), It.IsAny<IReadOnlyCollection<int>>(), It.IsAny<string?>()))
            .ReturnsAsync(new RezultatUskladivanja
            {
                Prijave = prijave,
                Odbijeni = odbijeni ?? new Dictionary<int, string>(),
                OznakaSesije = "1:" + string.Join(",", prijave)
            });
    }

    private static void NaDetalje(IActionResult rezultat, int id)
    {
        var preusmjerenje = Assert.IsType<RedirectToActionResult>(rezultat);
        Assert.Equal("Details", preusmjerenje.ActionName);
        Assert.Equal(id, preusmjerenje.RouteValues!["id"]);
    }

    [Fact]
    public async Task Index_UskladujeSesijuIPrikazujePopisStatusaIPozivnica()
    {
        _sesija.PostaviPrijave(3);
        _sesija.SetString("PrijaveKorisnika", "1:3");
        Uskladeno(new List<int> { 3, 4 });
        var popis = new PopisDogadajaModel
        {
            Dogadaji = new List<EventModel> { new() { Id = 3 } },
            Statusi = new Dictionary<int, string> { [3] = "U tijeku" }
        };
        var pozivnice = new List<PozivnicaNaDogadaj> { new() { DogadajId = 4 } };
        _dogadaji.Setup(d => d.Popis(It.IsAny<IReadOnlyCollection<int>>(), 1)).ReturnsAsync(popis);
        _sudionici.Setup(s => s.MojePozivnice(1)).ReturnsAsync(pozivnice);
        var kontroler = Kontroler();

        var pogled = Assert.IsType<ViewResult>(await kontroler.Index());

        Assert.Same(popis.Dogadaji, pogled.Model);
        Assert.Same(popis.Statusi, kontroler.ViewData["Statusi"]);
        Assert.Same(pozivnice, kontroler.ViewData["Pozivnice"]);
        Assert.Equal(new List<int> { 3, 4 }, _sesija.Prijave());
        Assert.Equal("1:3,4", _sesija.GetString("PrijaveKorisnika"));
        _sinkronizacija.Verify(s => s.Uskladi(1, It.Is<IReadOnlyCollection<int>>(p => p.SequenceEqual(new[] { 3 })), "1:3"), Times.Once());
    }

    [Fact]
    public async Task Details_PrikazujeDogadajSudionikeIRazlogOdbijenePrijave()
    {
        Uskladeno(new List<int>(), new Dictionary<int, string> { [5] = "Organizator te uklonio s ovog događaja." });
        var dogadaj = new EventModel { Id = 5 };
        var sudionici = new SudioniciDogadajaModel { DogadajId = 5 };
        _dogadaji.Setup(d => d.Detalji(5, It.IsAny<IReadOnlyCollection<int>>(), 1)).ReturnsAsync(dogadaj);
        _sudionici.Setup(s => s.Pregled(5, 1, "ana")).ReturnsAsync(sudionici);
        var kontroler = Kontroler();

        var pogled = Assert.IsType<ViewResult>(await kontroler.Details(5, "ana"));

        Assert.Same(dogadaj, pogled.Model);
        Assert.Same(sudionici, kontroler.ViewData["Sudionici"]);
        Assert.Equal("Organizator te uklonio s ovog događaja.", kontroler.TempData["Poruka"]);
    }

    [Theory]
    [InlineData(null, "Događaj je pokrenut. Prijave i pozivnice su zatvorene.")]
    [InlineData("Greška", "Greška")]
    public async Task Pokreni_PreusmjeravaSPorukom(string? greska, string poruka)
    {
        _dogadaji.Setup(d => d.Pokreni(5, 1)).ReturnsAsync(greska);
        var kontroler = Kontroler();

        NaDetalje(await kontroler.Pokreni(5), 5);
        Assert.Equal(poruka, kontroler.TempData["Poruka"]);
    }

    [Theory]
    [InlineData(true, null, "Prihvatio si pozivnicu i prijavljen si na događaj.")]
    [InlineData(true, "Događaj je popunjen.", "Događaj je popunjen.")]
    public async Task OdgovoriNaPozivnicu_SpremaNovePrijaveUSesiju(bool prihvati, string? greska, string poruka)
    {
        Uskladeno(new List<int> { 2 });
        _sudionici.Setup(s => s.Odgovori(5, 1, prihvati, It.IsAny<IReadOnlyCollection<int>>()))
            .ReturnsAsync(new RezultatOdgovora { Greska = greska, Prijave = new List<int> { 2, 5 } });
        var kontroler = Kontroler();

        NaDetalje(await kontroler.OdgovoriNaPozivnicu(5, prihvati), 5);

        Assert.Equal(poruka, kontroler.TempData["Poruka"]);
        Assert.Equal(new List<int> { 2, 5 }, _sesija.Prijave());
    }

    [Fact]
    public async Task Create_NeispravanUnosVracaObrazacBezSpremanja()
    {
        var kontroler = Kontroler();
        kontroler.ModelState.AddModelError("Naziv", "Unesi naziv događaja.");
        var model = new DogadajFormModel();

        Assert.Same(model, Assert.IsType<ViewResult>(await kontroler.Create(model)).Model);
        _dogadaji.Verify(d => d.Stvori(It.IsAny<DogadajFormModel>(), It.IsAny<int>()), Times.Never());
    }

    [Fact]
    public async Task Create_SpremaIPreusmjeravaNaNoviDogadaj()
    {
        var model = new DogadajFormModel();
        _dogadaji.Setup(d => d.Stvori(model, 1)).ReturnsAsync(42);
        var kontroler = Kontroler();

        NaDetalje(await kontroler.Create(model), 42);
        Assert.Equal("Događaj je stvoren.", kontroler.TempData["Poruka"]);
    }

    [Fact]
    public async Task Edit_ZakljucanDogadajVracaNaDetaljeSPorukom()
    {
        var zabrana = new RezultatUredivanja { Stanje = StanjeUredivanja.Zakljucano, Poruka = "Pokrenut događaj više se ne može uređivati." };
        _dogadaji.Setup(d => d.ObrazacZaUredivanje(5, 1)).ReturnsAsync(zabrana);
        var kontroler = Kontroler();

        NaDetalje(await kontroler.Edit(5), 5);
        Assert.Equal("Pokrenut događaj više se ne može uređivati.", kontroler.TempData["Poruka"]);
    }

    [Fact]
    public async Task Edit_GreskaPravilaSePrikazujeUzPolje()
    {
        var model = new DogadajUredivanjeModel { Id = 5 };
        _dogadaji.Setup(d => d.Uredi(model, 1, false)).ReturnsAsync(new RezultatUredivanja
        {
            Stanje = StanjeUredivanja.NeispravanUnos, Greska = new GreskaUnosa("MaxIgraca", "Premalo mjesta"), Model = model
        });
        var kontroler = Kontroler();
        kontroler.ModelState.AddModelError("Lokacija", "Unesi lokaciju.");

        var pogled = Assert.IsType<ViewResult>(await kontroler.Edit(model));

        Assert.Same(model, pogled.Model);
        Assert.Equal("Premalo mjesta", kontroler.ModelState["MaxIgraca"]!.Errors.Single().ErrorMessage);
    }
}
