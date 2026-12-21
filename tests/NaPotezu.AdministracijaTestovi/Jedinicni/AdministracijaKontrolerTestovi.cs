using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using NaPotezu.AdministracijaTestovi.Pomoc;
using NaPotezu.Web.Controllers;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services;

namespace NaPotezu.AdministracijaTestovi.Jedinicni;

public class AdministracijaKontrolerTestovi
{
    private readonly MockBaza _baza = new();
    private readonly Mock<AdministratorskoBrisanjeService> _servis;
    public AdministracijaKontrolerTestovi() { _servis = new(_baza.Db.Object, Mock.Of<IMemoryCache>()); }
    private AdministracijaController Kontroler()
        => KontrolerPomoc.Prijavi(new AdministracijaController(_baza.Db.Object, _servis.Object), 1, Uloge.Administrator);

    [Fact]
    public async Task Index_PripremaPopisKorisnika()
    {
        _baza.DodajKorisnika(2); _baza.DodajKorisnika(1);
        var model = Assert.IsType<List<Korisnik>>(Assert.IsType<ViewResult>(await Kontroler().Index()).Model);
        Assert.Equal(new[] { 1, 2 }, model.Select(k => k.Id));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Obrisi_GetVracaPotvrduIliNedostajuciRacun(bool postoji)
    {
        _servis.Setup(s => s.Pregled(2)).ReturnsAsync(postoji ? new BrisanjeKorisnikaModel { Id = 2 } : null);
        var rezultat = await Kontroler().Obrisi(2);
        if (postoji) Assert.Equal(2, Assert.IsType<BrisanjeKorisnikaModel>(Assert.IsType<ViewResult>(rezultat).Model).Id);
        else Assert.IsType<NotFoundResult>(rezultat);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("Potvrdi brisanje", true)]
    [InlineData("Nema korisnika", false)]
    public async Task Obrisi_PostObradujeOdgovorServisa(string? greska, bool postoji)
    {
        _servis.Setup(s => s.Obrisi(2, 1, true)).ReturnsAsync(greska);
        _servis.Setup(s => s.Pregled(2)).ReturnsAsync(postoji ? new BrisanjeKorisnikaModel { Id = 2 } : null);
        var kontroler = Kontroler();
        var rezultat = await kontroler.Obrisi(2, true);
        if (greska == null) Assert.Equal("Index", Assert.IsType<RedirectToActionResult>(rezultat).ActionName);
        else if (!postoji) Assert.IsType<NotFoundResult>(rezultat);
        else { Assert.IsType<ViewResult>(rezultat); Assert.False(kontroler.ModelState.IsValid); }
        _servis.Verify(s => s.Obrisi(2, 1, true), Times.Once());
    }
}
