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

    public DbSet<Dogadaj> Dogadaji => Set<Dogadaj>();
    public DbSet<SudionikDogadaja> SudioniciDogadaja => Set<SudionikDogadaja>();
    public DbSet<ModeratorskaEvidencija> ModeratorskeEvidencije => Set<ModeratorskaEvidencija>();
    public DbSet<Grupa> Grupe => Set<Grupa>();
    public DbSet<ClanGrupe> ClanoviGrupa => Set<ClanGrupe>();
    public DbSet<Pozivnica> Pozivnice => Set<Pozivnica>();
    public DbSet<Predmet> Predmeti => Set<Predmet>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        MapiranjeModeracije.Dodaj(b);
        MapiranjeGrupa.Dodaj(b);
        MapiranjePredmeta.Dodaj(b);

        b.Entity<Korisnik>()
            .HasIndex(k => k.Email)
            .IsUnique();

        b.Entity<Dogadaj>(e =>
        {
            e.Property(d => d.Naziv).IsRequired().HasMaxLength(100);
            e.Property(d => d.Igra).IsRequired().HasMaxLength(100);
            e.Property(d => d.Lokacija).IsRequired().HasMaxLength(150);
            e.Property(d => d.Opis).IsRequired().HasMaxLength(1000);

            e.HasOne(d => d.Organizator)
                .WithMany()
                .HasForeignKey(d => d.OrganizatorId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(d => d.Termin);
        });

        MapiranjeSudionika.Dodaj(b);
    }
}
