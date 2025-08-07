using System.Threading.Tasks;
using CleanArch.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CleanArch.MVC.Controllers {
    public class ProductsController : Controller {

        private readonly IProductService _productService;

        public ProductsController(IProductService productAppService) {
            _productService = productAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Index() {
            var result = await _productService.GetProducts();
            return View(result);
        }
    }
}
