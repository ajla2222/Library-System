using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Library.API.Data;

namespace Library.API.Data;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        // Use the same connection string you put in Program.cs
        optionsBuilder.UseNpgsql("Host=localhost; Port=5432; Database=library_db; Username=postgres; Password=ajlaalcani");

        return new AppDbContext(optionsBuilder.Options);
    }
}