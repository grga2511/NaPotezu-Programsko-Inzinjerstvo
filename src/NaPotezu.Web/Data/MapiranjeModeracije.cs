using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

public static class MapiranjeModeracije
{
    public static void Dodaj(ModelBuilder b)
    {
        b.Entity<Korisnik>().Property(k => k.Blokiran).HasDefaultValue(false);
        b.Entity<ModeratorskaEvidencija>(e =>
        {
            e.HasOne(m => m.Korisnik).WithMany().HasForeignKey(m => m.KorisnikId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(m => m.Moderator).WithMany().HasForeignKey(m => m.ModeratorId).OnDelete(DeleteBehavior.SetNull);
        });
    }
}
