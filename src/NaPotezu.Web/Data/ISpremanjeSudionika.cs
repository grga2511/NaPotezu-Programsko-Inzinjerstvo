using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

public interface ISpremanjeSudionika
{
    void Dodaj(SudionikDogadaja sudionik);
    void Obrisi(SudionikDogadaja sudionik);
    Task Spremi();
}
