using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public class PozivanjeSudionika
{
    public Dogadaj Dogadaj { get; set; } = new();
    public Korisnik? Pozvani { get; set; }
    public SudionikDogadaja? Postojeci { get; set; }
}

public abstract class PraviloPozivanja
{
    public abstract string? Provjeri(PozivanjeSudionika pozivanje);
}

public class PraviloOtvorenihPozivnica : PraviloPozivanja
{
    public override string? Provjeri(PozivanjeSudionika pozivanje)
    {
        return PravilaStatusa.Za(pozivanje.Dogadaj.Status).ProvjeriPozivnicu();
    }
}

public class PraviloAktivnogKorisnika : PraviloPozivanja
{
    public override string? Provjeri(PozivanjeSudionika pozivanje)
    {
        return pozivanje.Pozvani == null || pozivanje.Pozvani.Blokiran
            ? "Igrač nije pronađen ili je blokiran."
            : null;
    }
}

public class PraviloOrganizatora : PraviloPozivanja
{
    public override string? Provjeri(PozivanjeSudionika pozivanje)
    {
        return pozivanje.Pozvani?.Id == pozivanje.Dogadaj.OrganizatorId
            ? "Organizator je već na događaju."
            : null;
    }
}

public class PraviloBlokiranogSudionika : PraviloPozivanja
{
    public override string? Provjeri(PozivanjeSudionika pozivanje)
    {
        return pozivanje.Postojeci?.Status == StatusSudionika.Blokiran
            ? "Tom igraču zabranio si sudjelovanje. Prvo ga odblokiraj."
            : null;
    }
}

public class PraviloPostojecegSudionika : PraviloPozivanja
{
    public override string? Provjeri(PozivanjeSudionika pozivanje)
    {
        return pozivanje.Postojeci?.Status switch
        {
            StatusSudionika.Prijavljen => "Igrač je već prijavljen na ovaj događaj.",
            StatusSudionika.Pozvan => "Pozivnica tom igraču već čeka odgovor.",
            _ => null
        };
    }
}

public class PraviloSlobodnogMjesta : PraviloPozivanja
{
    public override string? Provjeri(PozivanjeSudionika pozivanje)
    {
        return pozivanje.Dogadaj.BrojIgraca >= pozivanje.Dogadaj.MaxIgraca
            ? "Događaj je popunjen, pa ne možeš pozivati nove igrače."
            : null;
    }
}
