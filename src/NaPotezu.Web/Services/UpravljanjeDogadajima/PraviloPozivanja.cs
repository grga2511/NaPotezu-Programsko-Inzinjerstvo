using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public class PozivanjeSudionika
{
    public Dogadaj Dogadaj { get; set; } = new();
    public Korisnik? Pozvani { get; set; }
    public bool JePrijatelj { get; set; }
    public SudionikDogadaja? Postojeci { get; set; }
}

public abstract class PraviloPozivanja
{
    public abstract string? Provjeri(PozivanjeSudionika pozivanje);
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

public class PraviloPrijatelja : PraviloPozivanja
{
    public override string? Provjeri(PozivanjeSudionika pozivanje)
    {
        return pozivanje.JePrijatelj ? null : "Možeš pozvati samo igrače iz svojih grupa.";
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
