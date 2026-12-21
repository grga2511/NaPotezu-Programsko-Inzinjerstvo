using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using NaPotezu.Web.Models;

namespace NaPotezu.AdministracijaTestovi.Pomoc;

public static class KontrolerPomoc
{
    public static T Prijavi<T>(T kontroler, int id = 1, string uloga = Uloge.Korisnik) where T : Controller
    {
        var kontekst = new DefaultHttpContext();
        kontekst.User = new ClaimsPrincipal(new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, id.ToString()),
            new Claim(ClaimTypes.Name, "Test"), new Claim(ClaimTypes.Role, uloga)
        }, "Test"));
        kontroler.ControllerContext = new ControllerContext { HttpContext = kontekst };
        kontroler.TempData = new TempDataDictionary(kontekst, Mock.Of<ITempDataProvider>());
        return kontroler;
    }
}
