using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public class GraditeljPregledaDogadaja
{
    private readonly SudioniciDogadajaModel _model;
    private readonly Dictionary<int, StatusSudionika> _statusi = new();
    private readonly int _organizatorId;

    public GraditeljPregledaDogadaja(Dogadaj dogadaj, int korisnikId)
    {
        var pravila = PravilaStatusa.Za(dogadaj.Status);
        _organizatorId = dogadaj.OrganizatorId;
        _model = new SudioniciDogadajaModel
        {
            DogadajId = dogadaj.Id,
            JeOrganizator = dogadaj.OrganizatorId == korisnikId,
            Status = pravila.Status,
            NazivStatusa = pravila.Naziv,
            PrimaPrijave = pravila.ProvjeriPrijavu() == null,
            DopustaOdjavu = pravila.ProvjeriOdjavu() == null,
            DopustaPozivnice = pravila.ProvjeriPozivnicu() == null,
            DopustaUpravljanje = pravila.ProvjeriUpravljanjeSudionicima() == null,
            MozePokrenuti = PrijelaziStatusa.Dopusten(pravila.Status, StatusDogadaja.Pokrenut),
            MozeZatvoriti = PrijelaziStatusa.Dopusten(pravila.Status, StatusDogadaja.Zatvoren)
        };
    }

    public bool ZaOrganizatora => _model.JeOrganizator;

    public GraditeljPregledaDogadaja SaZapisima(IEnumerable<SudionikDogadaja> zapisi, int korisnikId)
    {
        foreach (var zapis in zapisi)
        {
            _statusi[zapis.KorisnikId] = zapis.Status;
            if (zapis.KorisnikId == korisnikId)
            {
                _model.MojStatus = zapis.Status;
            }

            if (!ZaOrganizatora)
            {
                continue;
            }

            var prikaz = new SudionikPrikaz { KorisnikId = zapis.KorisnikId, Ime = zapis.Korisnik?.Ime ?? "", Status = zapis.Status };
            switch (zapis.Status)
            {
                case StatusSudionika.Prijavljen:
                    _model.Prijavljeni.Add(prikaz);
                    break;
                case StatusSudionika.Pozvan:
                    _model.Pozvani.Add(prikaz);
                    break;
                case StatusSudionika.Blokiran:
                    _model.Blokirani.Add(prikaz);
                    break;
            }
        }

        return this;
    }

    public GraditeljPregledaDogadaja SaPrijateljima(IEnumerable<Korisnik> prijatelji)
    {
        if (!ZaOrganizatora)
        {
            return this;
        }

        _model.Kandidati = prijatelji
            .Where(k => k.Id != _organizatorId && MozeSePozvati(k.Id))
            .Select(k => new SudionikPrikaz { KorisnikId = k.Id, Ime = k.Ime })
            .ToList();

        return this;
    }

    public GraditeljPregledaDogadaja SaPretragom(RezultatPronalaska? pretraga)
    {
        if (!ZaOrganizatora || pretraga == null)
        {
            return this;
        }

        _model.Upit = pretraga.Upit;
        _model.GreskaPretrage = pretraga.Greska;
        _model.RezultatiPretrage = pretraga.Igraci
            .Where(i => i.KorisnikId != _organizatorId)
            .Select(i => new SudionikPrikaz
            {
                KorisnikId = i.KorisnikId,
                Ime = i.Ime,
                Status = _statusi.TryGetValue(i.KorisnikId, out var status) ? status : null
            })
            .ToList();

        return this;
    }

    public SudioniciDogadajaModel Izgradi()
    {
        return _model;
    }

    private bool MozeSePozvati(int korisnikId)
    {
        return !_statusi.TryGetValue(korisnikId, out var status) || status == StatusSudionika.Uklonjen;
    }
}
