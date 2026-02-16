using BookStore.API.Models;
using BookStore.API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductControllers : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductControllers(IProductService productService){
            _productService = productService;
        }

        [HttpGet]
        public IActionResult GetAllProducts(){
            return Ok(_productService.GetAll());
        }

        [HttpPost]
        public IActionResult AddProduct(Product product){
            _productService.Add(product);
            return Ok("Product Added Successfully");
        }
    }
}
