using LibrarySystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Data;

public class LibrarySystemContext : DbContext
{
    public LibrarySystemContext(DbContextOptions<LibrarySystemContext> options) : base(options)
    {
    }

    public LibrarySystemContext()
    {
    }

    public DbSet<Book> Books { get; set; }
    public DbSet<Publisher> Publishers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            @"Data Source= WIN-FV6SMT2QNAT\AUTOLOT; Integrated Security= true; TrustServerCertificate= True; Initial Catalog= LibrarySystemDb;");
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Publisher>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Address).IsRequired().HasMaxLength(200);
            entity.Property(x => x.EstablishedYear);
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).IsRequired().HasMaxLength(200);
            entity.Property(x => x.AuthorName).IsRequired().HasMaxLength(100);
            entity.HasIndex(x => x.Isbn).IsUnique();
            entity.Property(x => x.Price).HasPrecision(18, 2);
        });
        
        base.OnModelCreating(modelBuilder);
    }
}