using System.ComponentModel.DataAnnotations;
using NaPotezu.Web.Models;

namespace NaPotezu.AdministracijaTestovi.Jedinicni;

public class ValidacijaModelaTestovi
{
    [Theory]
    [InlineData("grupa", "naziv", "", false)]
    [InlineData("grupa", "naziv", "Nova grupa", true)]
    [InlineData("grupa", "opis", null, true)]
    [InlineData("poziv", "email", "nije-email", false)]
    [InlineData("poziv", "email", "", false)]
    [InlineData("poziv", "email", "ana@primjer.hr", true)]
    [InlineData("predmet", "naslov", "", false)]
    [InlineData("predmet", "opis", "", false)]
    [InlineData("predmet", "naslov", "Problem", true)]
    [InlineData("mjera", "razlog", "", false)]
    [InlineData("mjera", "razlog", "Neprimjereno ponašanje", true)]
    public void ObaveznaPoljaIEmail_ProvjeravajuSePrijeObrade(string tip, string polje, string? vrijednost, bool valjan)
    {
        object model = tip switch
        {
            "grupa" => new GrupaFormModel { Naziv = polje == "naziv" ? vrijednost! : "Grupa", Opis = vrijednost },
            "poziv" => new PozivanjeModel { Email = vrijednost! },
            "predmet" => new NoviPredmetModel { Naslov = polje == "naslov" ? vrijednost! : "Naslov",
                Opis = polje == "opis" ? vrijednost! : "Opis" },
            _ => new MjeraModel { Razlog = vrijednost! }
        };
        Assert.Equal(valjan, Valjan(model));
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public void MaksimalneDuljine_PrihvacajuGranicuIOdbijajuPrekoracenje(int visak, bool valjan)
    {
        object[] modeli =
        {
            new GrupaFormModel { Naziv = new string('a', 80 + visak), Opis = new string('a', 500 + visak) },
            new NoviPredmetModel { Naslov = new string('a', 100 + visak), Opis = new string('a', 1500 + visak) },
            new ObradaPredmetaModel { Napomena = new string('a', 1000 + visak) },
            new MjeraModel { Razlog = new string('a', 500 + visak) },
            new Grupa { Naziv = new string('a', 80 + visak), Opis = "Opis" },
            new Predmet { Naslov = "Naslov", Opis = new string('a', 1500 + visak) },
            new ModeratorskaEvidencija { Razlog = new string('a', 500 + visak) }
        };
        foreach (object model in modeli) Assert.Equal(valjan, Valjan(model));
    }

    [Fact]
    public void EnumPolja_OdbijajuNepostojeceOpcije()
    {
        Assert.False(Valjan(new NoviPredmetModel { Naslov = "N", Opis = "O", Vrsta = (VrstaPredmeta)99 }));
        Assert.False(Valjan(new ObradaPredmetaModel { Status = (StatusPredmeta)99 }));
        Assert.False(Valjan(new ObradaPredmetaModel { Prioritet = (PrioritetPredmeta)99 }));
        Assert.False(Valjan(new MjeraModel { Razlog = "Razlog", Vrsta = (VrstaMjere)99 }));
    }

    private static bool Valjan(object model)
        => Validator.TryValidateObject(model, new ValidationContext(model), new List<ValidationResult>(), true);
}
