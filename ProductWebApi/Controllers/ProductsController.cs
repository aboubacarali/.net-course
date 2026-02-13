using Microsoft.AspNetCore.Mvc;
using ProductWebApi.Models;
using ProductWebApi.Services;

namespace ProductWebApi.Controllers;


    public class ProductsController : Controller
    {
        
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
        
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_productService.GetAll());
        }
        
        
        
        

        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("");
            }

            _productService.Add(product);
            return Created();
        }

    }
