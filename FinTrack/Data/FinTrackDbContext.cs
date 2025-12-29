using FinTrack.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace FinTrack.Data;

public class FinTrackDbContext : DbContext
{
    public FinTrackDbContext(DbContextOptions<FinTrackDbContext> options) : base(options) { }

    public DbSet<Person> Persons => Set<Person>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Person
        modelBuilder.Entity<Person>()
            .HasIndex(p => p.Name)
            .IsUnique();

        // Category
        modelBuilder.Entity<Category>()
            .HasIndex(c => c.Name)
            .IsUnique();

        // Transaction relationships
        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.Person)
            .WithMany(p => p.Transactions)
            .HasForeignKey(t => t.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.Category)
            .WithMany(c => c.Transactions)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Index pour requêtes par mois/personne
        modelBuilder.Entity<Transaction>()
            .HasIndex(t => new { t.PersonId, t.Date });

        modelBuilder.Entity<Transaction>()
            .HasIndex(t => new { t.Type, t.Date });

        // Seed léger (optionnel)
        modelBuilder.Entity<Person>().HasData(
            new Person { Id = 1, Name = "Moi" }
        );

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Salaire", TypeScope = TransactionType.Revenu },
            new Category { Id = 2, Name = "Courses", TypeScope = TransactionType.Depense },
            new Category { Id = 3, Name = "Loyer", TypeScope = TransactionType.Depense },
            new Category { Id = 4, Name = "Autre", TypeScope = null }
        );
    }
}
