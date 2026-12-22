using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

public interface ISpremanjeDogadaja
{
    Task Dodaj(Dogadaj dogadaj);
    Task Spremi(Dogadaj dogadaj);
    Task<bool> ZauzmiMjesto(int dogadajId);
    Task OslobodiMjesto(int dogadajId);
}
