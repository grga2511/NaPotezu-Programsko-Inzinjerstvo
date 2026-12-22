using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

public interface ICitanjeDogadaja
{
    Task<List<Dogadaj>> DohvatiSve();
    Task<Dogadaj?> DohvatiSOrganizatorom(int id);
    Task<Dogadaj?> Dohvati(int id);
    Task<bool> Postoji(int id);
}
