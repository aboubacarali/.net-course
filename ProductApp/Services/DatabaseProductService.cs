using ProductApp.Data;
using ProductApp.Models;

namespace ProductApp.Services;

public class DatabaseProductService : IProductService
{
    private readonly AppDbContext _context;

    public DatabaseProductService(AppDbContext context)
    {
        _context = context;
    }

    public List<Product> GetAll()
    {
        return _context.Products.ToList();
    }

    public void Add(Product product)
    {
        _context.Products.Add(product);
        _context.SaveChanges();
    }
}