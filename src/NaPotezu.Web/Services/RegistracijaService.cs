using System.ComponentModel.DataAnnotations;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;
using NaPotezu.Web.Services.Pravila;

namespace NaPotezu.Web.Services;

// S: pravila registracije odvojena su od obrasca i spremanja u bazu.
public class RegistracijaService
{
    private readonly ICitanjeKorisnika _citanje;
    private readonly IDodavanjeKorisnika _dodavanje;
    private readonly ProvjeraLozinke _provjera;

    // D: servis ovisi o sučeljima, a ne o SQLite kontekstu.
    public RegistracijaService(
        ICitanjeKorisnika citanje,
        IDodavanjeKorisnika dodavanje,
        ProvjeraLozinke provjera)
    {
        _citanje = citanje;
        _dodavanje = dodavanje;
        _provjera = provjera;
    }

    public async Task<string?> Registriraj(RegistracijaModel model)
    {
        bool valjan = Validator.TryValidateObject(
            model, new ValidationContext(model), null, true);

        if (!valjan)
        {
            return "Provjeri unesene podatke za registraciju.";
        }

        string email = model.Email.Trim().ToLowerInvariant();

        if (await _citanje.EmailZauzet(email, 0))
        {
            return "Račun s tom e-mail adresom već postoji.";
        }

        string? greska = _provjera.Provjeri(model.Lozinka);

        if (greska != null)
        {
            return greska;
        }

        Korisnik korisnik = new Korisnik();
        korisnik.Ime = model.Ime.Trim();
        korisnik.Email = email;
        korisnik.Lozinka = model.Lozinka;

        if (!await _dodavanje.Dodaj(korisnik))
        {
            return "Račun nije spremljen. Provjeri je li e-mail već zauzet.";
        }

        return null;
    }
}
