using LibrarySystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Data;

public class LibrarySystemContext : DbContext
{
    public LibrarySystemContext(DbContextOptions<LibrarySystemContext> options) : base(options)
    {
    }

    public DbSet<Book> Books { get; set; }
    public DbSet<Publisher> Publishers { get; set; }
    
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
            
            entity.HasOne(x => x.Publisher).WithMany(x => x.Books).HasForeignKey(x => x.PublisherId).OnDelete(DeleteBehavior.Cascade);
        });
        
        base.OnModelCreating(modelBuilder);
    }
}