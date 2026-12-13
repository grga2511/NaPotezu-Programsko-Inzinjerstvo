using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data.Filtri;

// OBRAZAC (Composite / kompozit): ovaj filtar sadrži druge filtre, ali je i sam
// FiltarDogadaja. Zato ga spremište koristi jednako kao i pojedinačni filtar
// i nikad ne mora znati filtrira li se po jednom kriteriju ili po njih pet.

// S: ova klasa samo spaja filtre, a nijedan kriterij ne poznaje.
public class KompozitniFiltar : FiltarDogadaja
{
    private readonly List<FiltarDogadaja> _djeca;

    public KompozitniFiltar(IEnumerable<FiltarDogadaja> djeca)
    {
        _djeca = djeca.ToList();
    }

    public int Broj => _djeca.Count;

    public override IQueryable<Dogadaj> Primijeni(IQueryable<Dogadaj> upit)
    {
        // O: novi kriterij ne mijenja ovu petlju.
        // Prazan kompozit ne sužava ništa, pa korisnik bez kriterija vidi sve događaje.
        foreach (FiltarDogadaja dijete in _djeca)
        {
            upit = dijete.Primijeni(upit);
        }

        return upit;
    }
}
