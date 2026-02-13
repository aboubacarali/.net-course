using Microsoft.AspNetCore.Mvc;
using ProductApp.Models;
using ProductApp.Services;

namespace ProductApp.Controllers;


    public class ProductsController : Controller
    {
        
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
        
        public IActionResult Index()
        {
            return View(_productService.GetAll());
        }
        
        public IActionResult Details(int id)
        {
            var product = new Product
            {
                Id = id,
                Name = "Produit test",
                Price = 99,
                Stock = 3
            };

            return View(product);
        }
        
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            _productService.Add(product);
            return RedirectToAction("Index");
        }

    }
