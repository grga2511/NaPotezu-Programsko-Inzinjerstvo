using NaPotezu.Web.Data.Filtri;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Services.Filtri;

// OBRAZAC (Builder / graditelj): složeni filtar sastavljamo korak po korak.
// Korisnik može ispuniti nijedan, jedan ili sve kriterije, pa se gotov objekt
// ne može dobiti jednim konstruktorom. Graditelj skriva to sastavljanje:
// pozivatelj dobije jedan FiltarDogadaja i ne zna da je unutra kompozit.

// S: ova klasa samo sastavlja filtar, a sama ne zna nijedan kriterij
// niti ikad dira bazu podataka.
public class GraditeljFiltra
{
    private readonly List<FiltarDogadaja> _dijelovi = new List<FiltarDogadaja>();

    // Koliko je kriterija korisnik stvarno ispunio.
    public int Broj => _dijelovi.Count;

    // Prazan dio preskačemo, pa neispunjeni kriterij ne sužava rezultat.
    public GraditeljFiltra Dodaj(FiltarDogadaja? dio)
    {
        if (dio != null)
        {
            _dijelovi.Add(dio);
        }

        return this;
    }

    // O: novi izvor filtra prolazi kroz istu petlju, bez izmjene ove klase.
    public GraditeljFiltra DodajIz(IEnumerable<IzvorFiltra> izvori, KriterijFiltra kriterij)
    {
        foreach (IzvorFiltra izvor in izvori)
        {
            Dodaj(izvor.Stvori(kriterij));
        }

        return this;
    }

    public FiltarDogadaja Izgradi()
    {
        return new KompozitniFiltar(_dijelovi);
    }
}
