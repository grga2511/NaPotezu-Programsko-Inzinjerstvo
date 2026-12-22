using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

public static class MapiranjeSudionika
{
    public static void Dodaj(ModelBuilder b)
    {
        b.Entity<SudionikDogadaja>(e =>
        {
            e.HasOne(s => s.Dogadaj).WithMany().HasForeignKey(s => s.DogadajId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(s => s.Korisnik).WithMany().HasForeignKey(s => s.KorisnikId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(s => new { s.DogadajId, s.KorisnikId }).IsUnique();
        });
    }
}
