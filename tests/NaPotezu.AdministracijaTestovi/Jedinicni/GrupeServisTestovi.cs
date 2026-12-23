using Moq;
using NaPotezu.AdministracijaTestovi.Pomoc;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.Grupe;

namespace NaPotezu.AdministracijaTestovi.Jedinicni;

public class GrupeServisTestovi
{
    [Fact]
    public async Task Stvori_SpremaGrupuIAdministratoraKaoClana()
    {
        var baza = new MockBaza();
        var servis = new GrupeService(baza.Db.Object);
        int id = await servis.Stvori(new GrupaFormModel { Naziv = " Igrači ", Opis = null }, 1);
        Assert.Equal("Igrači", Assert.Single(baza.Grupe).Naziv);
        Assert.Equal("", baza.Grupe[0].Opis);
        Assert.Equal(id, Assert.Single(baza.Clanovi).GrupaId);
        Assert.Equal(1, baza.Clanovi[0].KorisnikId);
        baza.ProvjeriSpremanje(Times.Exactly(2));
        baza.Transakcija.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Once());
        Assert.True(await servis.JeAdministrator(id, 1));
        Assert.False(await servis.JeAdministrator(id, 2));
        Assert.True(await servis.JeClan(id, 1));
        Assert.False(await servis.JeClan(id, 2));
    }

    [Theory]
    [InlineData(false, null)]
    [InlineData(true, null)]
    [InlineData(true, " Opis ")]
    public async Task Spremi_ProvjeravaPostojanjeIUreduje(bool postoji, string? opis)
    {
        var baza = new MockBaza();
        if (postoji) baza.Grupe.Add(new Grupa { Id = 3, Naziv = "Staro" });
        var greska = await new GrupeService(baza.Db.Object).Spremi(3,
            new GrupaFormModel { Naziv = " Novo ", Opis = opis });
        Assert.Equal(postoji, greska == null);
        if (postoji)
        {
            Assert.Equal("Novo", baza.Grupe[0].Naziv);
            Assert.Equal((opis ?? "").Trim(), baza.Grupe[0].Opis);
        }
        baza.ProvjeriSpremanje(postoji ? Times.Once() : Times.Never());
    }

    [Theory]
    [InlineData("novi", true)]
    [InlineData("odbijen", true)]
    [InlineData("prihvacen", true)]
    [InlineData("nedostaje", false)]
    [InlineData("blokiran", false)]
    [InlineData("clan", false)]
    [InlineData("ceka", false)]
    public async Task Pozovi_ProvjeravaClanstvoIPrethodnuPozivnicu(string slucaj, bool uspjeh)
    {
        var baza = new MockBaza();
        var korisnik = baza.DodajKorisnika();
        if (slucaj == "nedostaje") baza.Korisnici.Clear();
        if (slucaj == "blokiran") korisnik.Blokiran = true;
        if (slucaj == "clan") baza.Clanovi.Add(new ClanGrupe { GrupaId = 3, KorisnikId = 1 });
        if (slucaj is "odbijen" or "prihvacen" or "ceka") baza.Pozivnice.Add(new Pozivnica
        {
            Id = 4, GrupaId = 3, KorisnikId = 1, Status = slucaj == "odbijen"
                ? StatusPozivnice.Odbijena : slucaj == "prihvacen" ? StatusPozivnice.Prihvacena : StatusPozivnice.NaCekanju
        });
        var greska = await new PozivniceService(baza.Db.Object).Pozovi(3, " TEST1@PRIMJER.HR ");
        Assert.Equal(uspjeh, greska == null);
        baza.ProvjeriSpremanje(uspjeh ? Times.Once() : Times.Never());
        if (uspjeh) Assert.Equal(StatusPozivnice.NaCekanju, Assert.Single(baza.Pozivnice).Status);
    }

    [Theory]
    [InlineData("prihvati", true)]
    [InlineData("odbij", true)]
    [InlineData("vec-clan", true)]
    [InlineData("tuda", false)]
    [InlineData("odgovorena", false)]
    [InlineData("nedostaje", false)]
    public async Task Odgovori_MijenjaStatusISamoJednomDodajeClana(string slucaj, bool uspjeh)
    {
        var baza = new MockBaza();
        var poziv = new Pozivnica { Id = 4, GrupaId = 3, KorisnikId = 1 };
        if (slucaj != "nedostaje") baza.Pozivnice.Add(poziv);
        if (slucaj == "tuda") poziv.KorisnikId = 2;
        if (slucaj == "odgovorena") poziv.Status = StatusPozivnice.Odbijena;
        if (slucaj == "vec-clan") baza.Clanovi.Add(new ClanGrupe { GrupaId = 3, KorisnikId = 1 });
        bool prihvati = slucaj != "odbij";
        Assert.Equal(uspjeh, await new PozivniceService(baza.Db.Object).Odgovori(4, 1, prihvati) == null);
        baza.ProvjeriSpremanje(uspjeh ? Times.Once() : Times.Never());
        if (uspjeh)
        {
            Assert.Equal(prihvati ? StatusPozivnice.Prihvacena : StatusPozivnice.Odbijena, poziv.Status);
            Assert.Equal(prihvati ? 1 : 0, baza.Clanovi.Count);
        }
        baza.Transakcija.Verify(t => t.CommitAsync(It.IsAny<CancellationToken>()), uspjeh ? Times.Once() : Times.Never());
    }
}
