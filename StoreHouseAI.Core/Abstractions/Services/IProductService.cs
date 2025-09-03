// Service/Interfaces/IProductService.cs
using StoreHouseAI.Core.DTOs;

namespace StoreHouseAI.Core.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
    }
}
