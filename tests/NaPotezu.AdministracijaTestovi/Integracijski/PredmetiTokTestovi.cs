using System.Net;
using NaPotezu.AdministracijaTestovi.Pomoc;
using NaPotezu.Web.Models;

namespace NaPotezu.AdministracijaTestovi.Integracijski;

public class PredmetiTokTestovi
{
    [Fact]
    public async Task Podrska_OdSlanjaDoOdgovoraAdministratora()
    {
        using var app = new TestnaAplikacija();
        using var korisnik = await app.Prijavi("AutorTest");
        using var admin = await app.Prijavi("AdminTest", Uloge.Administrator);
        using var drugi = await app.Prijavi("DrugiTest");
        var pocetak = await WebObrazac.Stranica(korisnik, "/Predmeti");
        Assert.NotNull(pocetak.QuerySelector(".empty"));
        var obrazac = await WebObrazac.Stranica(korisnik, "/Predmeti/Create");
        Assert.NotNull(obrazac.QuerySelector("input[name='Naslov'][required]"));
        Assert.NotNull(obrazac.QuerySelector("textarea[name='Opis'][maxlength='1500']"));
        var poslan = await WebObrazac.Posalji(korisnik, "/Predmeti/Create", "/Predmeti/Create",
            ("Naslov", "Problem s događajem"), ("Opis", "Ne mogu se pridružiti."), ("Vrsta", "Podrska"));
        Assert.Equal(HttpStatusCode.Redirect, poslan.StatusCode);
        var predmet = app.UBazi(db => db.Predmeti.Single());
        Assert.Equal(app.Id("AutorTest"), predmet.AutorId);
        int id = predmet.Id;
        string detalji = "/Predmeti/Details/" + id;
        WebObrazac.Zabrana(await drugi.GetAsync(detalji));
        var mojPrikaz = await WebObrazac.Stranica(korisnik, detalji);
        Assert.Null(mojPrikaz.QuerySelector("form[action='/Predmeti/Spremi']"));
        Assert.Contains("Odgovor još nije upisan", mojPrikaz.Body!.TextContent);
        var adminPrikaz = await WebObrazac.Stranica(admin, detalji);
        Assert.NotNull(adminPrikaz.QuerySelector("select[name='Obrada.Status']"));
        string adminId = app.Id("AdminTest").ToString();
        var obrada = await WebObrazac.Posalji(admin, detalji, "/Predmeti/Spremi",
            ("Obrada.Id", id.ToString()), ("Obrada.Status", "UObradi"),
            ("Obrada.Prioritet", "Visok"), ("Obrada.DodijeljenId", adminId));
        Assert.Equal(HttpStatusCode.Redirect, obrada.StatusCode);
        Assert.Contains("U obradi", (await WebObrazac.Stranica(korisnik, detalji)).Body!.TextContent);
        Assert.Contains("U obradi", (await WebObrazac.Stranica(admin, "/Predmeti")).Body!.TextContent);
        await WebObrazac.Posalji(admin, detalji, "/Predmeti/Spremi", ("Obrada.Id", id.ToString()),
            ("Obrada.Status", "Rijeseno"), ("Obrada.Prioritet", "Visok"),
            ("Obrada.DodijeljenId", adminId), ("Obrada.Napomena", " Problem je riješen. "));
        var spremljen = app.UBazi(db => db.Predmeti.Single());
        Assert.Equal(StatusPredmeta.Rijeseno, spremljen.Status);
        Assert.Equal(PrioritetPredmeta.Visok, spremljen.Prioritet);
        Assert.Equal("Problem je riješen.", spremljen.Napomena);
        Assert.Contains("Problem je riješen.", (await WebObrazac.Stranica(korisnik, detalji)).Body!.TextContent);
        Assert.NotNull((await WebObrazac.Stranica(korisnik, "/Predmeti")).QuerySelector(".empty"));
        Assert.Contains("Riješeno", (await WebObrazac.Stranica(admin, "/Predmeti?otvoreni=false")).Body!.TextContent);
        var nedostaje = await admin.GetAsync("/Predmeti/Details/999999");
        Assert.Equal(HttpStatusCode.NotFound, nedostaje.StatusCode);
    }

    [Fact]
    public async Task Strategy_IzborNaStraniciMijenjaRedoslijed()
    {
        using var app = new TestnaAplikacija();
        using var admin = await app.Prijavi("AdminTest", Uloge.Administrator);
        int autor = app.Id("AdminTest");
        app.UBazi(db =>
        {
            db.Predmeti.AddRange(new Predmet { Naslov = "Stariji nizak", Opis = "Opis", AutorId = autor,
                Prioritet = PrioritetPredmeta.Nizak, KreiranUtc = new DateTime(2026,1,1) },
                new Predmet { Naslov = "Noviji visok", Opis = "Opis", AutorId = autor,
                Prioritet = PrioritetPredmeta.Visok, KreiranUtc = new DateTime(2026,1,2) });
            return db.SaveChanges();
        });
        var hitni = await WebObrazac.Stranica(admin, "/Predmeti?sortiranje=prioritet");
        var stariji = await WebObrazac.Stranica(admin, "/Predmeti?sortiranje=datum");
        Assert.Contains("Noviji visok", hitni.QuerySelector("article h2")!.TextContent);
        Assert.Contains("Stariji nizak", stariji.QuerySelector("article h2")!.TextContent);
        Assert.NotNull(stariji.QuerySelector("option[value='datum'][selected]"));
    }
}
