using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using NaPotezu.AdministracijaTestovi.Pomoc;
using NaPotezu.Web.Controllers;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.Moderacija;

namespace NaPotezu.AdministracijaTestovi.Jedinicni;

public class ModeracijaKontrolerTestovi
{
    private readonly MockBaza _baza = new();
    private readonly Mock<ModeracijaService> _servis;
    public ModeracijaKontrolerTestovi() { _servis = new(_baza.Db.Object, Mock.Of<IMemoryCache>()); }
    private ModeracijaController Kontroler()
        => KontrolerPomoc.Prijavi(new ModeracijaController(_baza.Db.Object, _servis.Object), 1, Uloge.Moderator);

    [Fact]
    public async Task Index_VracaSamoObicneKorisnike()
    {
        _baza.DodajKorisnika(1, Uloge.Moderator); _baza.DodajKorisnika(2);
        var model = Assert.IsType<List<Korisnik>>(Assert.IsType<ViewResult>(await Kontroler().Index()).Model);
        Assert.Equal(2, Assert.Single(model).Id);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Mjera_GetProvjeravaKorisnika(bool postoji)
    {
        if (postoji) _baza.DodajKorisnika(2);
        var rezultat = await Kontroler().Mjera(2);
        if (postoji) Assert.Equal(2, Assert.IsType<MjeraModel>(Assert.IsType<ViewResult>(rezultat).Model).KorisnikId);
        else Assert.IsType<NotFoundResult>(rezultat);
    }

    [Theory]
    [InlineData(false, null, false)]
    [InlineData(true, "Greška", true)]
    [InlineData(true, null, true)]
    public async Task Mjera_PostObradujeModelIGresku(bool valjan, string? greska, bool postoji)
    {
        if (postoji) _baza.DodajKorisnika(2);
        var kontroler = Kontroler();
        var model = new MjeraModel { KorisnikId = 2, Razlog = "Razlog" };
        if (!valjan) kontroler.ModelState.AddModelError("Razlog", "Obavezno");
        _servis.Setup(s => s.Primijeni(model, 1)).ReturnsAsync(greska);
        var rezultat = await kontroler.Mjera(model);
        if (valjan && greska == null) Assert.Equal("Evidencija", Assert.IsType<RedirectToActionResult>(rezultat).ActionName);
        else { Assert.IsType<ViewResult>(rezultat); Assert.False(kontroler.ModelState.IsValid); }
        _servis.Verify(s => s.Primijeni(model, 1), valjan ? Times.Once() : Times.Never());
    }

    [Fact]
    public async Task Evidencija_VracaSveAMojeMjereSamoMojeZapise()
    {
        _baza.Mjere.AddRange(new[]
        {
            new ModeratorskaEvidencija { Id = 1, KorisnikId = 1, KreiranaUtc = new DateTime(2026,1,1) },
            new ModeratorskaEvidencija { Id = 2, KorisnikId = 2, KreiranaUtc = new DateTime(2026,1,2) }
        });
        var kontroler = Kontroler();
        var svi = Assert.IsType<List<ModeratorskaEvidencija>>(Assert.IsType<ViewResult>(await kontroler.Evidencija()).Model);
        Assert.Equal(new[] { 2, 1 }, svi.Select(m => m.Id));
        var moje = Assert.IsType<List<ModeratorskaEvidencija>>(Assert.IsType<ViewResult>(await kontroler.MojeMjere()).Model);
        Assert.Equal(1, Assert.Single(moje).Id);
    }
}
