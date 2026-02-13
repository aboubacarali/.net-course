using Microsoft.EntityFrameworkCore;
using MiniLinkApi.Models;

namespace MiniLinkApi.Data;

public class AppDbContext :  DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<ShortenedLink> Links => Set<ShortenedLink>();
}