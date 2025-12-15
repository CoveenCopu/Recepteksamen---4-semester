using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Context;

public class AppDbContext : DbContext
{
    public DbSet<Laegehus> Laegehuse => Set<Laegehus>();
    public DbSet<Apotek> Apoteker => Set<Apotek>();
    public DbSet<Recept> Recepter => Set<Recept>();
    public DbSet<Ordination> Ordinationer => Set<Ordination>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Laegehus>().HasKey(l => l.Ydernummer);

        modelBuilder.Entity<Laegehus>().HasData(
            new Laegehus { Ydernummer = "1001", Navn = "Lægehus A" },
            new Laegehus { Ydernummer = "1002", Navn = "Lægehus B" },
            new Laegehus { Ydernummer = "1003", Navn = "Lægehus C" }
        );

        modelBuilder.Entity<Apotek>().HasData(
            new Apotek { Id = 1, Navn = "København Apotek", Adresse = "Centervej 1" },
            new Apotek { Id = 2, Navn = "Glostrup Apotek", Adresse = "Hovedgade 22" },
            new Apotek { Id = 3, Navn = "Køge Apotek", Adresse = "Torvet 3" }
        );
    }
}
