using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

public static class MapiranjeGrupa
{
    public static void Dodaj(ModelBuilder b)
    {
        b.Entity<Grupa>().HasOne(g => g.Administrator).WithMany()
            .HasForeignKey(g => g.AdministratorId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<ClanGrupe>(e =>
        {
            e.HasOne(c => c.Grupa).WithMany().HasForeignKey(c => c.GrupaId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(c => c.Korisnik).WithMany().HasForeignKey(c => c.KorisnikId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(c => new { c.GrupaId, c.KorisnikId }).IsUnique();
        });
        b.Entity<Pozivnica>(e =>
        {
            e.HasOne(p => p.Grupa).WithMany().HasForeignKey(p => p.GrupaId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(p => p.Korisnik).WithMany().HasForeignKey(p => p.KorisnikId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(p => new { p.GrupaId, p.KorisnikId }).IsUnique();
        });
    }
}
