
using StoreHouseAI.Core.DTOs;
using StoreHouseAI.Core.Interfaces;

namespace StoreHouseAI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService productService;

        public ProductController(IProductService _productService) 
        { 
            productService = _productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProductsAsync()
        {
            IEnumerable<ProductDto> products = await productService.GetAllProductsAsync();
            return Ok(products);
        }
    }
}
