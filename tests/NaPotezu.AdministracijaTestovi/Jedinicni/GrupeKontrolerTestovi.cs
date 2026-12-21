using Microsoft.AspNetCore.Mvc;
using Moq;
using NaPotezu.AdministracijaTestovi.Pomoc;
using NaPotezu.Web.Controllers;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.Grupe;

namespace NaPotezu.AdministracijaTestovi.Jedinicni;

public class GrupeKontrolerTestovi
{
    private readonly MockBaza _baza = new();
    private readonly Mock<GrupaFacade> _fasada;
    public GrupeKontrolerTestovi()
    {
        _fasada = new(new GrupeService(_baza.Db.Object), new PozivniceService(_baza.Db.Object));
    }
    private GrupeController Kontroler() => KontrolerPomoc.Prijavi(new GrupeController(_baza.Db.Object, _fasada.Object));

    [Fact]
    public async Task Index_PripremaSamoMojeGrupeIPozivniceNaCekanju()
    {
        _baza.Grupe.AddRange(new[] { new Grupa { Id = 3 }, new Grupa { Id = 4 } });
        _baza.Clanovi.Add(new ClanGrupe { GrupaId = 3, KorisnikId = 1 });
        _baza.Pozivnice.AddRange(new[]
        {
            new Pozivnica { Id = 1, KorisnikId = 1 }, new Pozivnica { Id = 2, KorisnikId = 2 },
            new Pozivnica { Id = 3, KorisnikId = 1, Status = StatusPozivnice.Odbijena }
        });
        var model = Assert.IsType<GrupePregledModel>(Assert.IsType<ViewResult>(await Kontroler().Index()).Model);
        Assert.Equal(3, Assert.Single(model.Grupe).Id);
        Assert.Equal(1, Assert.Single(model.Pozivnice).Id);
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, false)]
    [InlineData(true, true, false)]
    [InlineData(true, true, true)]
    public async Task Details_ProvjeravaClanaIPrikazPozivnica(bool clan, bool postoji, bool admin)
    {
        if (postoji) _baza.Grupe.Add(new Grupa { Id = 3 });
        _baza.Pozivnice.Add(new Pozivnica { GrupaId = 3 });
        _fasada.Setup(f => f.JeClan(3, 1)).ReturnsAsync(clan);
        _fasada.Setup(f => f.JeAdministrator(3, 1)).ReturnsAsync(admin);
        var rezultat = await Kontroler().Details(3);
        if (!clan) Assert.IsType<ForbidResult>(rezultat);
        else if (!postoji) Assert.IsType<NotFoundResult>(rezultat);
        else
        {
            var model = Assert.IsType<GrupaDetaljiModel>(Assert.IsType<ViewResult>(rezultat).Model);
            Assert.Equal(admin, model.JeAdministrator);
            Assert.Equal(admin ? 1 : 0, model.Pozivnice.Count);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Create_ProvjeravaModelIPozivaFasadu(bool valjan)
    {
        var kontroler = Kontroler();
        Assert.IsType<GrupaFormModel>(Assert.IsType<ViewResult>(kontroler.Create()).Model);
        var model = new GrupaFormModel { Naziv = "Grupa" };
        if (!valjan) kontroler.ModelState.AddModelError("Naziv", "Obavezno");
        _fasada.Setup(f => f.Stvori(model, 1)).ReturnsAsync(3);
        var rezultat = await kontroler.Create(model);
        if (valjan) Assert.Equal(3, Assert.IsType<RedirectToActionResult>(rezultat).RouteValues!["id"]);
        else Assert.IsType<ViewResult>(rezultat);
        _fasada.Verify(f => f.Stvori(model, 1), valjan ? Times.Once() : Times.Never());
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task Edit_ProvjeravaVlasnikaIModel(bool admin, bool valjan)
    {
        _baza.Grupe.Add(new Grupa { Id = 3, Naziv = "Grupa", Opis = "Opis" });
        _fasada.Setup(f => f.JeAdministrator(3, 1)).ReturnsAsync(admin);
        var kontroler = Kontroler();
        var get = await kontroler.Edit(3);
        if (admin) Assert.Equal("Grupa", Assert.IsType<GrupaFormModel>(Assert.IsType<ViewResult>(get).Model).Naziv);
        else Assert.IsType<ForbidResult>(get);
        var model = new GrupaFormModel { Naziv = "Novo" };
        if (!valjan) kontroler.ModelState.AddModelError("Naziv", "Obavezno");
        var post = await kontroler.Edit(3, model);
        if (!admin) Assert.IsType<ForbidResult>(post);
        else if (!valjan) Assert.IsType<ViewResult>(post);
        else Assert.IsType<RedirectToActionResult>(post);
        _fasada.Verify(f => f.Uredi(3, model, 1), admin && valjan ? Times.Once() : Times.Never());
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task Pozovi_ProvjeravaVlasnikaIModel(bool admin, bool valjan)
    {
        _fasada.Setup(f => f.JeAdministrator(3, 1)).ReturnsAsync(admin);
        var kontroler = Kontroler();
        var model = new PozivanjeModel { GrupaId = 3, Email = "test@primjer.hr" };
        if (!valjan) kontroler.ModelState.AddModelError("Email", "Krivo");
        var rezultat = await kontroler.Pozovi(model);
        if (!admin) Assert.IsType<ForbidResult>(rezultat);
        else Assert.IsType<RedirectToActionResult>(rezultat);
        _fasada.Verify(f => f.Pozovi(model, 1), admin && valjan ? Times.Once() : Times.Never());
    }

    [Theory]
    [InlineData(true, null)]
    [InlineData(false, null)]
    [InlineData(true, "Greška")]
    public async Task Odgovori_ProsljedujeOdgovorIPostavljaPoruku(bool prihvati, string? greska)
    {
        var kontroler = Kontroler();
        _fasada.Setup(f => f.Odgovori(4, 1, prihvati)).ReturnsAsync(greska);
        Assert.IsType<RedirectToActionResult>(await kontroler.Odgovori(4, prihvati));
        _fasada.Verify(f => f.Odgovori(4, 1, prihvati), Times.Once());
        Assert.Equal(greska ?? (prihvati ? "Pridružio si se grupi." : "Pozivnica je odbijena."), kontroler.TempData["Poruka"]);
    }
}
