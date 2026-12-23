using System.Net;
using Microsoft.EntityFrameworkCore;
using NaPotezu.AdministracijaTestovi.Pomoc;
using NaPotezu.Web.Models;

namespace NaPotezu.AdministracijaTestovi.Integracijski;

public class BrisanjeTokTestovi
{
    [Fact]
    public async Task Brisanje_UklanjaRacunIVlasnickeZapiseACuvaEvidenciju()
    {
        using var app = new TestnaAplikacija();
        using var admin = await app.Prijavi("AdminTest", Uloge.Administrator);
        using var cilj = await app.Prijavi("CiljTest");
        int id = app.Id("CiljTest"); int adminId = app.Id("AdminTest");
        app.UBazi(db =>
        {
            var grupa = new Grupa { Naziv = "Grupa cilja", AdministratorId = id };
            db.Grupe.Add(grupa);
            db.Dogadaji.Add(new Dogadaj { Naziv = "Događaj cilja", Igra = "Catan", Lokacija = "Zagreb",
                Opis = "Opis", Termin = DateTime.Today.AddDays(1), MaxIgraca = 4, OrganizatorId = id });
            db.Predmeti.Add(new Predmet { Naslov = "Sačuvana podrška", Opis = "Opis", AutorId = id });
            db.ModeratorskeEvidencije.Add(new ModeratorskaEvidencija { KorisnikId = id,
                ModeratorId = adminId, ImeKorisnika = "CiljTest", Razlog = "Sačuvana evidencija" });
            db.SaveChanges();
            db.ClanoviGrupa.Add(new ClanGrupe { GrupaId = grupa.Id, KorisnikId = id });
            db.Pozivnice.Add(new Pozivnica { GrupaId = grupa.Id, KorisnikId = adminId });
            return db.SaveChanges();
        });
        string putanja = "/Administracija/Obrisi/" + id;
        var potvrda = await WebObrazac.Stranica(admin, putanja);
        Assert.NotNull(potvrda.QuerySelector("input[name='Potvrda'][type='checkbox']"));
        Assert.Contains("CiljTest", potvrda.Body!.TextContent);
        Assert.Contains("1", potvrda.QuerySelector(".warning-box")!.TextContent);
        var nepotvrden = await WebObrazac.Posalji(admin, putanja, putanja, ("id", id.ToString()), ("potvrda", "false"));
        Assert.Equal(HttpStatusCode.OK, nepotvrden.StatusCode);
        Assert.True(app.UBazi(db => db.Korisnici.Any(k => k.Id == id)));
        var obrisan = await WebObrazac.Posalji(admin, putanja, putanja, ("id", id.ToString()), ("potvrda", "true"));
        Assert.Equal(HttpStatusCode.Redirect, obrisan.StatusCode);
        Assert.Contains("trajno obrisan", (await WebObrazac.Stranica(admin, "/Administracija")).Body!.TextContent);
        app.UBazi(db =>
        {
            Assert.False(db.Korisnici.Any(k => k.Id == id));
            Assert.False(db.Dogadaji.Any(d => d.OrganizatorId == id));
            Assert.False(db.Grupe.Any(g => g.AdministratorId == id));
            Assert.Empty(db.ClanoviGrupa); Assert.Empty(db.Pozivnice);
            Assert.Null(db.Predmeti.Single().AutorId);
            Assert.Null(db.ModeratorskeEvidencije.Single().KorisnikId);
            Assert.Equal("CiljTest", db.ModeratorskeEvidencije.Single().ImeKorisnika);
            Assert.NotEmpty(db.Dogadaji); // Početni događaji drugih korisnika ostaju.
            Assert.NotNull(db.Korisnici.Find(adminId));
            using var naredba = db.Database.GetDbConnection().CreateCommand();
            db.Database.OpenConnection(); naredba.CommandText = "PRAGMA foreign_key_check";
            using var citanje = naredba.ExecuteReader(); Assert.False(citanje.Read());
            return true;
        });
        Assert.Contains("/Account/Login", (await cilj.GetAsync("/Grupe")).Headers.Location?.ToString());
        Assert.Contains("Obrisan korisnik", (await WebObrazac.Stranica(admin, "/Predmeti/Details/1")).Body!.TextContent);
        Assert.Contains("Sačuvana evidencija", (await WebObrazac.Stranica(admin, "/Moderacija/Evidencija")).Body!.TextContent);
    }

    [Fact]
    public async Task Administrator_NeBriseSebeINepostojeciRacunVraca404()
    {
        using var app = new TestnaAplikacija();
        using var admin = await app.Prijavi("AdminTest", Uloge.Administrator);
        int id = app.Id("AdminTest");
        var rezultat = await WebObrazac.Posalji(admin, "/Administracija/Obrisi/" + id,
            "/Administracija/Obrisi/" + id, ("id", id.ToString()), ("potvrda", "true"));
        Assert.Equal(HttpStatusCode.OK, rezultat.StatusCode);
        Assert.True(app.UBazi(db => db.Korisnici.Any(k => k.Id == id)));
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync("/Administracija/Obrisi/999999")).StatusCode);
    }
}
