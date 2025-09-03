using Microsoft.AspNetCore.Mvc;
using StoreHouseAI.Web.Models;
using System.Threading.Tasks;

namespace StoreHouseAI.Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService) 
        { 
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        public async Task<IActionResult> GetProducts()
        {
            IEnumerable<ProductViewModel>? products = await _productService.GetProducts();
            return Ok(products);
        }
    }
}
