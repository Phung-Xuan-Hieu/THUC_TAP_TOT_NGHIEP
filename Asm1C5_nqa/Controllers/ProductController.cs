using Asm1C5_nqa.Services.LoginServices;
using Microsoft.AspNetCore.Mvc;

namespace Asm1C5_nqa.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductService _productService;

        public ProductController(ProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetProducts();

            return View();
        }
    }
}
