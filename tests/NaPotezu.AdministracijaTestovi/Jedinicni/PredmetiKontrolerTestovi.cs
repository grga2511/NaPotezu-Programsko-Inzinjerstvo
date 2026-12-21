using Microsoft.AspNetCore.Mvc;
using Moq;
using NaPotezu.AdministracijaTestovi.Pomoc;
using NaPotezu.Web.Controllers;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.Predmeti;

namespace NaPotezu.AdministracijaTestovi.Jedinicni;

public class PredmetiKontrolerTestovi
{
    private readonly MockBaza _baza = new();
    private readonly Mock<ObradaPredmetaService> _servis;
    public PredmetiKontrolerTestovi() { _servis = new(_baza.Db.Object); }
    private PredmetiController Kontroler(string uloga = Uloge.Korisnik)
        => KontrolerPomoc.Prijavi(new PredmetiController(_baza.Db.Object, _servis.Object), 1, uloga);

    [Theory]
    [InlineData(Uloge.Administrator, true, "prioritet", 2)]
    [InlineData(Uloge.Administrator, false, "datum", 3)]
    [InlineData(Uloge.Korisnik, true, "datum", 1)]
    public async Task Index_FiltriraOvlastiStatusISortiranje(string uloga, bool otvoreni, string sortiranje, int broj)
    {
        _baza.Predmeti.AddRange(new[]
        {
            new Predmet { Id = 1, AutorId = 1, Prioritet = PrioritetPredmeta.Nizak, KreiranUtc = new DateTime(2026,1,1) },
            new Predmet { Id = 2, AutorId = 2, Prioritet = PrioritetPredmeta.Visok, KreiranUtc = new DateTime(2026,1,2) },
            new Predmet { Id = 3, AutorId = 1, Status = StatusPredmeta.Rijeseno, KreiranUtc = new DateTime(2026,1,3) }
        });
        var view = Assert.IsType<ViewResult>(await Kontroler(uloga).Index(sortiranje, otvoreni));
        var model = Assert.IsType<List<Predmet>>(view.Model);
        Assert.Equal(broj, model.Count);
        Assert.Equal(sortiranje == "prioritet" ? 2 : 1, model[0].Id);
    }

    [Theory]
    [InlineData(0, Uloge.Korisnik, "nedostaje")]
    [InlineData(2, Uloge.Korisnik, "zabrana")]
    [InlineData(1, Uloge.Korisnik, "prikaz")]
    [InlineData(2, Uloge.Administrator, "prikaz")]
    public async Task Details_ProvjeravaPostojanjeIVlasnika(int autor, string uloga, string ishod)
    {
        _baza.DodajKorisnika(1, Uloge.Administrator);
        if (autor != 0) _baza.Predmeti.Add(new Predmet { Id = 3, AutorId = autor });
        var rezultat = await Kontroler(uloga).Details(3);
        if (ishod == "nedostaje") Assert.IsType<NotFoundResult>(rezultat);
        else if (ishod == "zabrana") Assert.IsType<ForbidResult>(rezultat);
        else
        {
            var model = Assert.IsType<PredmetDetaljiModel>(Assert.IsType<ViewResult>(rezultat).Model);
            Assert.Equal(3, model.Obrada.Id);
            Assert.Equal(uloga == Uloge.Administrator ? 1 : 0, model.Administratori.Count);
        }
    }

    [Fact]
    public async Task Create_GetPripremaKorisnikeIOdabirePodrsku()
    {
        _baza.DodajKorisnika(); _baza.DodajKorisnika(2);
        var kontroler = Kontroler();
        var model = Assert.IsType<NoviPredmetModel>(Assert.IsType<ViewResult>(await kontroler.Create()).Model);
        Assert.Equal(VrstaPredmeta.Podrska, model.Vrsta);
        Assert.Equal(2, Assert.Single(Assert.IsType<List<OdabirKorisnika>>(kontroler.ViewData["Korisnici"])).Id);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task Create_PostObradujeValjanostIGreskuServisa(bool valjan, bool uspjeh)
    {
        var kontroler = Kontroler();
        var model = new NoviPredmetModel { Naslov = "Naslov", Opis = "Opis" };
        if (!valjan) kontroler.ModelState.AddModelError("Naslov", "Obavezno");
        _servis.Setup(s => s.Stvori(model, 1)).ReturnsAsync(uspjeh ? null : "Greška servisa");
        var rezultat = await kontroler.Create(model);
        if (uspjeh) Assert.IsType<RedirectToActionResult>(rezultat);
        else { Assert.IsType<ViewResult>(rezultat); Assert.False(kontroler.ModelState.IsValid); }
        _servis.Verify(s => s.Stvori(model, 1), valjan ? Times.Once() : Times.Never());
    }

    [Theory]
    [InlineData(false, null)]
    [InlineData(true, null)]
    [InlineData(true, "Greška servisa")]
    public async Task Spremi_PostavljaPorukuIVracaNaDetalje(bool valjan, string? greska)
    {
        var kontroler = Kontroler(Uloge.Administrator);
        var model = new ObradaPredmetaModel { Id = 3 };
        if (!valjan) kontroler.ModelState.AddModelError("Status", "Krivo");
        _servis.Setup(s => s.Spremi(model, 1)).ReturnsAsync(greska);
        var redirect = Assert.IsType<RedirectToActionResult>(await kontroler.Spremi(model));
        Assert.Equal("Details", redirect.ActionName); Assert.Equal(3, redirect.RouteValues!["id"]);
        _servis.Verify(s => s.Spremi(model, 1), valjan ? Times.Once() : Times.Never());
        Assert.NotNull(kontroler.TempData["Poruka"]);
    }
}
