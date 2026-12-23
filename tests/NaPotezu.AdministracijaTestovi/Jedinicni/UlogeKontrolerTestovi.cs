using Microsoft.AspNetCore.Mvc;
using Moq;
using NaPotezu.AdministracijaTestovi.Pomoc;
using NaPotezu.Web.Controllers;
using NaPotezu.Web.Models;

namespace NaPotezu.AdministracijaTestovi.Jedinicni;

public class UlogeKontrolerTestovi
{
    [Theory]
    [InlineData(Uloge.Korisnik)]
    [InlineData(Uloge.Moderator)]
    [InlineData(Uloge.Administrator)]
    public async Task Promijeni_MijenjaSamoTrenutnoPrijavljenogKorisnika(string uloga)
    {
        var baza = new MockBaza();
        var moj = baza.DodajKorisnika(); var drugi = baza.DodajKorisnika(2);
        var kontroler = KontrolerPomoc.Prijavi(new UlogeController(baza.Db.Object));
        var rezultat = Assert.IsType<RedirectToActionResult>(await kontroler.Promijeni(uloga));
        Assert.Equal("Profile", rezultat.ControllerName);
        Assert.Equal(uloga, moj.Uloga); Assert.Equal(Uloge.Korisnik, drugi.Uloga);
        baza.ProvjeriSpremanje(Times.Once());
    }

    [Fact]
    public async Task Promijeni_OdbijaNepostojecuUloguIliKorisnika()
    {
        var baza = new MockBaza();
        var kontroler = KontrolerPomoc.Prijavi(new UlogeController(baza.Db.Object));
        Assert.IsType<BadRequestResult>(await kontroler.Promijeni("Superadmin"));
        Assert.IsType<NotFoundResult>(await kontroler.Promijeni(Uloge.Administrator));
        baza.ProvjeriSpremanje(Times.Never());
    }
}
