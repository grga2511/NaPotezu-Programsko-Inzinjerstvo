using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

public static class MapiranjePredmeta
{
    public static void Dodaj(ModelBuilder b)
    {
        b.Entity<Korisnik>().Property(k => k.Uloga).HasMaxLength(20).HasDefaultValue(Uloge.Korisnik);
        b.Entity<Predmet>(e =>
        {
            // Evidencija ostaje i kada administrator izbriše povezani račun.
            e.HasOne(p => p.Autor).WithMany().HasForeignKey(p => p.AutorId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(p => p.PrijavljeniKorisnik).WithMany().HasForeignKey(p => p.PrijavljeniKorisnikId)
                .OnDelete(DeleteBehavior.SetNull);
            e.HasOne(p => p.Dodijeljen).WithMany().HasForeignKey(p => p.DodijeljenId)
                .OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(p => p.Status);
        });
    }
}
