using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LibrarySystem.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<LibrarySystemContext>
{
    public LibrarySystemContext CreateDbContext(string[] args = null)
    {
        var optionsBuilder = new DbContextOptionsBuilder<LibrarySystemContext>();
        optionsBuilder.UseSqlServer(
            @"Data Sourcea= /*Your name win machine*/\;/*Your bd*/ Integrated Security= true; TrustServerCertificate= True; Initial Catalog= LibrarySystemDb;");

        return new LibrarySystemContext(optionsBuilder.Options);
    }
}