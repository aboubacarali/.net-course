using ProductApp.Models;

namespace ProductApp.Services;

public interface IProductService
{
    List<Product> GetAll();
    void Add(Product product);
}