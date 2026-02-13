using ProductApp.Models;
using ProductWebApi.Models;

namespace ProductWebApi.Services;

public interface IProductService
{
    List<Product> GetAll();
    void Add(Product product);
}