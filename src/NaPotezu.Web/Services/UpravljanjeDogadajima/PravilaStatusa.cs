using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public abstract class PravilaStatusa
{
    public abstract StatusDogadaja Status { get; }
    public abstract string Naziv { get; }

    public abstract string? ProvjeriPrijavu();
    public abstract string? ProvjeriOdjavu();
    public abstract string? ProvjeriPozivnicu();
    public abstract string? ProvjeriUredivanje();
    public abstract string? ProvjeriUpravljanjeSudionicima();

    public static PravilaStatusa Za(StatusDogadaja status)
    {
        return status switch
        {
            StatusDogadaja.Pokrenut => new PravilaPokrenutog(),
            StatusDogadaja.Zatvoren => new PravilaZatvorenog(),
            _ => new PravilaOtvorenog()
        };
    }
}

public class PravilaOtvorenog : PravilaStatusa
{
    public override StatusDogadaja Status => StatusDogadaja.Otvoren;
    public override string Naziv => "Prijave otvorene";

    public override string? ProvjeriPrijavu() => null;
    public override string? ProvjeriOdjavu() => null;
    public override string? ProvjeriPozivnicu() => null;
    public override string? ProvjeriUredivanje() => null;
    public override string? ProvjeriUpravljanjeSudionicima() => null;
}

public class PravilaPokrenutog : PravilaStatusa
{
    public override StatusDogadaja Status => StatusDogadaja.Pokrenut;
    public override string Naziv => "U tijeku";

    public override string? ProvjeriPrijavu() => "Događaj je već pokrenut, pa su prijave zatvorene.";
    public override string? ProvjeriOdjavu() => "Događaj je već pokrenut, pa se više ne možeš odjaviti.";
    public override string? ProvjeriPozivnicu() => "Događaj je već pokrenut, pa više ne prima pozivnice.";
    public override string? ProvjeriUredivanje() => "Pokrenut događaj više se ne može uređivati.";
    public override string? ProvjeriUpravljanjeSudionicima() => null;
}

public class PravilaZatvorenog : PravilaStatusa
{
    public override StatusDogadaja Status => StatusDogadaja.Zatvoren;
    public override string Naziv => "Zatvoren";

    public override string? ProvjeriPrijavu() => "Događaj je zatvoren, pa su prijave zatvorene.";
    public override string? ProvjeriOdjavu() => "Događaj je zatvoren, pa se više ne možeš odjaviti.";
    public override string? ProvjeriPozivnicu() => "Događaj je zatvoren, pa više ne prima pozivnice.";
    public override string? ProvjeriUredivanje() => "Zatvoren događaj više se ne može uređivati.";
    public override string? ProvjeriUpravljanjeSudionicima() => "Događaj je zatvoren, pa se popis sudionika više ne mijenja.";
}
