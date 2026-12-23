using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using MockQueryable.Moq;
using Moq;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;

namespace NaPotezu.AdministracijaTestovi.Pomoc;

// Jedinični testovi ne otvaraju SQLite: upiti, upisi i transakcije su mockovi.
public class MockBaza
{
    public Mock<NaPotezuDbContext> Db { get; }
    public Mock<IDbContextTransaction> Transakcija { get; } = new();
    public List<Korisnik> Korisnici { get; } = new();
    public List<Predmet> Predmeti { get; } = new();
    public List<Grupa> Grupe { get; } = new();
    public List<ClanGrupe> Clanovi { get; } = new();
    public List<Pozivnica> Pozivnice { get; } = new();
    public List<ModeratorskaEvidencija> Mjere { get; } = new();
    public List<Dogadaj> Dogadaji { get; } = new();

    public MockBaza()
    {
        Db = new Mock<NaPotezuDbContext>(new DbContextOptions<NaPotezuDbContext>());
        DodajSkup(Korisnici); DodajSkup(Predmeti); DodajSkup(Grupe);
        DodajSkup(Clanovi); DodajSkup(Pozivnice); DodajSkup(Mjere); DodajSkup(Dogadaji);
        var facade = new Mock<DatabaseFacade>(Db.Object);
        facade.Setup(d => d.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Transakcija.Object);
        Db.SetupGet(d => d.Database).Returns(facade.Object);
        Db.Setup(d => d.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
    }

    private void DodajSkup<T>(List<T> podaci) where T : class
    {
        var skup = podaci.BuildMockDbSet();
        var id = typeof(T).GetProperty("Id")!;
        skup.Setup(s => s.FindAsync(It.IsAny<object[]>())).Returns((object[] kljucevi) =>
            new ValueTask<T?>(podaci.FirstOrDefault(x => (int)id.GetValue(x)! == (int)kljucevi[0])));
        skup.Setup(s => s.Add(It.IsAny<T>())).Callback<T>(x =>
        {
            if ((int)id.GetValue(x)! == 0)
                id.SetValue(x, podaci.Select(p => (int)id.GetValue(p)!).DefaultIfEmpty().Max() + 1);
            podaci.Add(x);
        });
        skup.Setup(s => s.Remove(It.IsAny<T>())).Callback<T>(x => podaci.Remove(x));
        Db.Setup(d => d.Set<T>()).Returns(skup.Object);
    }

    public Korisnik DodajKorisnika(int id = 1, string uloga = Uloge.Korisnik)
    {
        var korisnik = new Korisnik { Id = id, Ime = "Korisnik " + id,
            Email = "test" + id + "@primjer.hr", Lozinka = "Test123!", Uloga = uloga };
        Korisnici.Add(korisnik);
        return korisnik;
    }

    public void ProvjeriSpremanje(Times puta)
        => Db.Verify(d => d.SaveChangesAsync(It.IsAny<CancellationToken>()), puta);
}
