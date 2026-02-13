using Microsoft.EntityFrameworkCore;
using ProductApp.Models;
using ProductWebApi.Models;

namespace ProductWebApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
}