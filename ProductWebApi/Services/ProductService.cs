using ProductApp.Models;
using ProductWebApi.Models;

namespace ProductWebApi.Services;

public class ProductService : IProductService
{
    private static List<Product> _products = new List<Product>
    {
        new Product { Id = 1, Name = "Clavier", Price = 50, Stock = 10 },
        new Product { Id = 2, Name = "Souris", Price = 20, Stock = 5 }
    };

    public List<Product> GetAll()
    {
        return _products;
    }

    public void Add(Product product)
    {
        product.Id = _products.Count + 1;
        _products.Add(product);
    }
}
