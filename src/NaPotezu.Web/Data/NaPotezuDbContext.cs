using Microsoft.EntityFrameworkCore;
using NaPotezu.Web.Models;

namespace NaPotezu.Web.Data;

public class NaPotezuDbContext : DbContext
{
    public NaPotezuDbContext(DbContextOptions<NaPotezuDbContext> options)
        : base(options)
    {
    }

    public DbSet<Korisnik> Korisnici => Set<Korisnik>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Korisnik>()
            .HasIndex(k => k.Email)
            .IsUnique();
    }
}
