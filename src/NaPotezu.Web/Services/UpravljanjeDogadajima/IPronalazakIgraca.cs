using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.UpravljanjeDogadajima;

public interface IPronalazakIgraca
{
    Task<RezultatPronalaska> Pronadi(string? upit, int organizatorId);
}

public class RezultatPronalaska
{
    public string Upit { get; set; } = "";
    public string? Greska { get; set; }
    public List<SudionikPrikaz> Igraci { get; set; } = new();
}
