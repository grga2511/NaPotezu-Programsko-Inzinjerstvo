using NaPotezu.Web.Data;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public class UpravljanjeDogadajimaService : IUpravljanjeDogadajima
{
    public const string SamoOrganizator = "Samo organizator može uređivati ovaj događaj.";

    private readonly ICitanjeDogadaja _citanje;
    private readonly ISpremanjeDogadaja _spremanje;
    private readonly ProvjeraDogadaja _provjera;
    private readonly PrikazDogadaja _prikaz;
    private readonly TimeProvider _vrijeme;

    public UpravljanjeDogadajimaService(
        ICitanjeDogadaja citanje,
        ISpremanjeDogadaja spremanje,
        ProvjeraDogadaja provjera,
        PrikazDogadaja prikaz,
        TimeProvider vrijeme)
    {
        _citanje = citanje;
        _spremanje = spremanje;
        _provjera = provjera;
        _prikaz = prikaz;
        _vrijeme = vrijeme;
    }

    public async Task<PopisDogadajaModel> Popis(IReadOnlyCollection<int> prijave, int korisnikId)
    {
        var dogadaji = await _citanje.DohvatiSve();
        return new PopisDogadajaModel
        {
            Dogadaji = dogadaji.Select(d => _prikaz.Prikazi(d, prijave, korisnikId)).ToList(),
            Statusi = dogadaji
                .Where(d => d.Status != StatusDogadaja.Otvoren)
                .ToDictionary(d => d.Id, d => PravilaStatusa.Za(d.Status).Naziv)
        };
    }

    public Task<string?> Pokreni(int id, int korisnikId)
    {
        return PromijeniStatus(id, korisnikId, StatusDogadaja.Pokrenut, "pokrenuti");
    }

    public Task<string?> Zatvori(int id, int korisnikId)
    {
        return PromijeniStatus(id, korisnikId, StatusDogadaja.Zatvoren, "zatvoriti");
    }

    private async Task<string?> PromijeniStatus(int id, int korisnikId, StatusDogadaja novi, string radnja)
    {
        var dogadaj = await _citanje.Dohvati(id);
        if (dogadaj == null)
        {
            return "Događaj ne postoji.";
        }

        if (dogadaj.OrganizatorId != korisnikId)
        {
            return "Samo organizator može mijenjati status događaja.";
        }

        if (!PrijelaziStatusa.Dopusten(dogadaj.Status, novi))
        {
            return $"Događaj u stanju „{PravilaStatusa.Za(dogadaj.Status).Naziv}” ne može se {radnja}.";
        }

        dogadaj.Status = novi;
        await _spremanje.Spremi(dogadaj);
        return null;
    }

    public async Task<EventModel?> Detalji(int id, IReadOnlyCollection<int> prijave, int korisnikId)
    {
        var dogadaj = await _citanje.DohvatiSOrganizatorom(id);
        return dogadaj == null ? null : _prikaz.Prikazi(dogadaj, prijave, korisnikId);
    }

    public Task<Dogadaj?> Pronadi(int id)
    {
        return _citanje.Dohvati(id);
    }

    public Task<bool> Postoji(int id)
    {
        return _citanje.Postoji(id);
    }

    public DogadajFormModel NoviObrazac()
    {
        return new DogadajFormModel
        {
            Termin = _vrijeme.GetLocalNow().Date.AddDays(7).AddHours(18)
        };
    }

    public async Task<int> Stvori(DogadajFormModel model, int korisnikId)
    {
        var dogadaj = new Dogadaj
        {
            Naziv = model.Naziv.Trim(),
            Igra = model.Igra.Trim(),
            Lokacija = model.Lokacija.Trim(),
            Termin = model.Termin!.Value,
            Opis = (model.Opis ?? "").Trim(),
            MaxIgraca = model.MaxIgraca!.Value,
            BrojIgraca = 1,
            OrganizatorId = korisnikId
        };

        await _spremanje.Dodaj(dogadaj);
        return dogadaj.Id;
    }

    public async Task<RezultatUredivanja> ObrazacZaUredivanje(int id, int korisnikId)
    {
        var dogadaj = await _citanje.Dohvati(id);
        var zabrana = Zabrana(dogadaj, korisnikId);
        if (zabrana != null)
        {
            return zabrana;
        }

        return new RezultatUredivanja
        {
            Stanje = StanjeUredivanja.Uspjeh,
            Model = new DogadajUredivanjeModel
            {
                Id = dogadaj!.Id,
                Naziv = dogadaj.Naziv,
                Igra = dogadaj.Igra,
                BrojIgraca = dogadaj.BrojIgraca,
                Lokacija = dogadaj.Lokacija,
                Termin = dogadaj.Termin,
                Opis = dogadaj.Opis,
                MaxIgraca = dogadaj.MaxIgraca
            }
        };
    }

    public async Task<RezultatUredivanja> Uredi(DogadajUredivanjeModel model, int korisnikId, bool unosIspravan)
    {
        var dogadaj = await _citanje.Dohvati(model.Id);
        var zabrana = Zabrana(dogadaj, korisnikId);
        if (zabrana != null)
        {
            return zabrana;
        }

        var greska = _provjera.Provjeri(model, dogadaj!);
        if (greska != null || !unosIspravan)
        {
            model.Naziv = dogadaj!.Naziv;
            model.Igra = dogadaj.Igra;
            model.BrojIgraca = dogadaj.BrojIgraca;
            return new RezultatUredivanja
            {
                Stanje = StanjeUredivanja.NeispravanUnos,
                Greska = greska,
                Model = model
            };
        }

        dogadaj!.Lokacija = model.Lokacija.Trim();
        dogadaj.Termin = model.Termin!.Value;
        dogadaj.Opis = (model.Opis ?? "").Trim();
        dogadaj.MaxIgraca = model.MaxIgraca!.Value;

        await _spremanje.Spremi(dogadaj);

        return new RezultatUredivanja { Stanje = StanjeUredivanja.Uspjeh, Model = model };
    }

    private static RezultatUredivanja? Zabrana(Dogadaj? dogadaj, int korisnikId)
    {
        if (dogadaj == null)
        {
            return new RezultatUredivanja { Stanje = StanjeUredivanja.NijePronaden };
        }

        if (dogadaj.OrganizatorId != korisnikId)
        {
            return new RezultatUredivanja { Stanje = StanjeUredivanja.NijeOrganizator, Poruka = SamoOrganizator };
        }

        var zakljucano = PravilaStatusa.Za(dogadaj.Status).ProvjeriUredivanje();
        if (zakljucano != null)
        {
            return new RezultatUredivanja { Stanje = StanjeUredivanja.Zakljucano, Poruka = zakljucano };
        }

        return null;
    }
}
