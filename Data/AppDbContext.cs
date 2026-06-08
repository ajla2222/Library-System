using Microsoft.EntityFrameworkCore;
using Library.API.Models;

namespace Library.API.Data;

public class AppDbContext : DbContext
{
    // You MUST pass the options to the base class
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
}