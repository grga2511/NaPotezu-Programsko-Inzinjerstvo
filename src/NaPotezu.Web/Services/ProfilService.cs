using System.ComponentModel.DataAnnotations;
using NaPotezu.Web.Data;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services;

// S: pravila uređivanja profila odvojena su od HTTP-a i rada SQLite spremišta.
public class ProfilService
{
    private readonly ICitanjeKorisnika _citanje;
    private readonly ISpremanjeKorisnika _spremanje;

    // D: ovisimo o sučeljima, a ne o KorisniciBaza ili NaPotezuDbContext.
    public ProfilService(ICitanjeKorisnika citanje, ISpremanjeKorisnika spremanje)
    {
        _citanje = citanje;
        _spremanje = spremanje;
    }

    public async Task<ProfilModel?> Dohvati(int id)
    {
        var korisnik = await _citanje.Dohvati(id);
        if (korisnik == null)
        {
            return null;
        }

        ProfilModel model = new ProfilModel();
        model.Ime = korisnik.Ime;
        model.Email = korisnik.Email;
        return model;
    }

    public async Task<string?> Spremi(int id, ProfilModel model)
    {
        bool valjan = Validator.TryValidateObject(model, new ValidationContext(model), null, true);
        if (!valjan)
        {
            return "Provjeri unesene podatke profila.";
        }

        string email = model.Email.Trim().ToLowerInvariant();
        if (await _citanje.EmailZauzet(email, id))
        {
            return "Ta e-mail adresa već je zauzeta.";
        }

        bool spremljeno = await _spremanje.SpremiProfil(id, model.Ime.Trim(), email);
        if (!spremljeno)
        {
            return "Podaci nisu spremljeni. Račun više ne postoji ili je e-mail zauzet.";
        }
        return null;
    }
}
