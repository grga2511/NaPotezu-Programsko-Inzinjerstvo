using Moq;
using NaPotezu.AdministracijaTestovi.Pomoc;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.Predmeti;

namespace NaPotezu.AdministracijaTestovi.Jedinicni;

public class PredmetiServisTestovi
{
    [Theory]
    [InlineData(VrstaPredmeta.Podrska, null, true)]
    [InlineData(VrstaPredmeta.Podrska, 2, true)]
    [InlineData(VrstaPredmeta.Prijava, 2, true)]
    [InlineData(VrstaPredmeta.Prijava, 1, false)]
    [InlineData(VrstaPredmeta.Prijava, 99, false)]
    [InlineData(VrstaPredmeta.Prijava, null, false)]
    public async Task Stvori_ProvjeravaPrijavljenogKorisnika(VrstaPredmeta vrsta, int? cilj, bool uspjeh)
    {
        var baza = new MockBaza();
        baza.DodajKorisnika(); baza.DodajKorisnika(2);
        var servis = new ObradaPredmetaService(baza.Db.Object);
        var model = new NoviPredmetModel { Naslov = " Naslov ", Opis = " Opis ",
            Vrsta = vrsta, PrijavljeniKorisnikId = cilj };
        Assert.Equal(uspjeh, await servis.Stvori(model, 1) == null);
        baza.ProvjeriSpremanje(uspjeh ? Times.Once() : Times.Never());
        if (uspjeh)
        {
            var predmet = Assert.Single(baza.Predmeti);
            Assert.Equal("Naslov", predmet.Naslov);
            Assert.Equal("Opis", predmet.Opis);
            Assert.Equal(1, predmet.AutorId);
            Assert.Equal(vrsta == VrstaPredmeta.Prijava ? cilj : null, predmet.PrijavljeniKorisnikId);
        }
        else Assert.Empty(baza.Predmeti);
    }

    [Theory]
    [InlineData("nedostaje-admin", "Nemaš pravo")]
    [InlineData("korisnik", "Nemaš pravo")]
    [InlineData("blokiran-admin", "Nemaš pravo")]
    [InlineData("nedostaje-predmet", "više ne postoji")]
    [InlineData("kriva-dodjela", "aktivnog administratora")]
    [InlineData("blokirana-dodjela", "aktivnog administratora")]
    [InlineData("bez-odgovora", "upiši odgovor")]
    [InlineData("bez-dodjele", "Dodijeli predmet")]
    public async Task Spremi_OdbijaNeispravnuObradu(string slucaj, string poruka)
    {
        var baza = new MockBaza();
        var admin = baza.DodajKorisnika(1, Uloge.Administrator);
        var drugi = baza.DodajKorisnika(2, Uloge.Administrator);
        baza.Predmeti.Add(new Predmet { Id = 3, Naslov = "Izvorno" });
        var model = new ObradaPredmetaModel { Id = 3, DodijeljenId = 1,
            Status = StatusPredmeta.Rijeseno, Napomena = "Riješeno" };
        if (slucaj == "nedostaje-admin") baza.Korisnici.Clear();
        if (slucaj == "korisnik") admin.Uloga = Uloge.Korisnik;
        if (slucaj == "blokiran-admin") admin.Blokiran = true;
        if (slucaj == "nedostaje-predmet") baza.Predmeti.Clear();
        if (slucaj == "kriva-dodjela") model.DodijeljenId = 99;
        if (slucaj == "blokirana-dodjela") { model.DodijeljenId = 2; drugi.Blokiran = true; }
        if (slucaj == "bez-odgovora") model.Napomena = " ";
        if (slucaj == "bez-dodjele") model.DodijeljenId = null;
        var greska = await new ObradaPredmetaService(baza.Db.Object).Spremi(model, 1);
        Assert.Contains(poruka, greska);
        baza.ProvjeriSpremanje(Times.Never());
    }

    [Theory]
    [InlineData(StatusPredmeta.Novo, false, null)]
    [InlineData(StatusPredmeta.UObradi, true, " ")]
    [InlineData(StatusPredmeta.Rijeseno, true, " Odgovor ")]
    public async Task Spremi_SpremaValjanuObradu(StatusPredmeta status, bool dodjela, string? napomena)
    {
        var baza = new MockBaza();
        baza.DodajKorisnika(1, Uloge.Administrator);
        var predmet = new Predmet { Id = 3 };
        baza.Predmeti.Add(predmet);
        var model = new ObradaPredmetaModel { Id = 3, Status = status,
            DodijeljenId = dodjela ? 1 : null, Prioritet = PrioritetPredmeta.Visok, Napomena = napomena };
        Assert.Null(await new ObradaPredmetaService(baza.Db.Object).Spremi(model, 1));
        Assert.Equal(status, predmet.Status);
        Assert.Equal(model.DodijeljenId, predmet.DodijeljenId);
        Assert.Equal(PrioritetPredmeta.Visok, predmet.Prioritet);
        Assert.Equal((napomena ?? "").Trim(), predmet.Napomena);
        baza.ProvjeriSpremanje(Times.Once());
    }
}
