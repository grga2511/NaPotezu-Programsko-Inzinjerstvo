using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Caching.Memory;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Security;

// Jednostavna oznaka vrijedi dok se lozinka ne promijeni ili račun ne obriše.
// Oznake su u memoriji, pa se nakon restarta aplikacije korisnici ponovno prijavljuju.
// D: korisnika provjeravamo preko ICitanjeKorisnika, bez izravne ovisnosti o SQLite kontekstu.
public class ProvjeraPrijave : CookieAuthenticationEvents
{
    private readonly ICitanjeKorisnika _citanje;
    private readonly IMemoryCache _cache;

    public ProvjeraPrijave(ICitanjeKorisnika citanje, IMemoryCache cache)
    {
        _citanje = citanje;
        _cache = cache;
    }

    public override Task SigningIn(CookieSigningInContext context)
    {
        string? id = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        string kljuc = "prijava-" + id;
        string? verzija = _cache.Get<string>(kljuc);
        if (verzija == null)
        {
            verzija = Guid.NewGuid().ToString();
            _cache.Set(kljuc, verzija);
        }

        var identity = context.Principal?.Identity as ClaimsIdentity;
        if (identity != null)
        {
            identity.AddClaim(new Claim("VerzijaPrijave", verzija));
        }
        return Task.CompletedTask;
    }

    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        string? id = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        string? verzija = context.Principal?.FindFirstValue("VerzijaPrijave");
        string? spremljenaVerzija = _cache.Get<string>("prijava-" + id);
        Korisnik? korisnik = null;
        if (int.TryParse(id, out int korisnikId))
        {
            korisnik = await _citanje.Dohvati(korisnikId);
        }

        if (korisnik == null || korisnik.Blokiran || verzija == null || verzija != spremljenaVerzija)
        {
            context.RejectPrincipal();
            context.HttpContext.Session.Clear();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return;
        }
        // Ovlasti čitamo iz baze; stari kolačić ne zadržava promijenjenu ulogu.
        if (context.Principal?.FindFirstValue(ClaimTypes.Role) != korisnik.Uloga ||
            context.Principal?.Identity?.Name != korisnik.Ime)
        {
            var identity = new ClaimsIdentity(context.Principal!.Claims,
                CookieAuthenticationDefaults.AuthenticationScheme);
            foreach (var claim in identity.FindAll(ClaimTypes.Role).Concat(identity.FindAll(ClaimTypes.Name)).ToList())
                identity.RemoveClaim(claim);
            identity.AddClaim(new Claim(ClaimTypes.Role, korisnik.Uloga));
            identity.AddClaim(new Claim(ClaimTypes.Name, korisnik.Ime));
            context.ReplacePrincipal(new ClaimsPrincipal(identity));
            context.ShouldRenew = true;
        }
    }
}
