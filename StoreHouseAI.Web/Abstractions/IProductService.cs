using StoreHouseAI.Web.Models;

namespace StoreHouseAI.Web.Abstractions
{
    public interface IProductService
    {
        Task<IEnumerable<ProductViewModel>?> GetProducts();
    }
}
